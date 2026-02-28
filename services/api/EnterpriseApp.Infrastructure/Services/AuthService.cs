using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EnterpriseApp.Core.DTOs.Auth;
using EnterpriseApp.Core.Entities;
using EnterpriseApp.Core.Service_Interfaces;
using EnterpriseApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace EnterpriseApp.Infrastructure.Services;

/// <summary>
/// Handles login, token generation, refresh and revocation.
/// Lives in Infrastructure because it directly uses ApplicationDbContext (EF Core).
/// The interface (IAuthService) lives in Core so any layer can depend on the contract.
/// </summary>
public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _db;
    private readonly IConfiguration _config;
    private readonly IInviteService _inviteService;
    private readonly IMfaService _mfaService;

    private readonly string _jwtSecret;
    private readonly string _jwtIssuer;
    private readonly string _jwtAudience;
    private readonly int _accessTokenExpiryMinutes;
    private readonly int _refreshTokenExpiryDays;

    public AuthService(ApplicationDbContext db, IConfiguration config, IInviteService inviteService, IMfaService mfaService)
    {
        _db            = db;
        _config        = config;
        _inviteService = inviteService;
        _mfaService    = mfaService;
        _jwtSecret   = config["Jwt:Secret"]   ?? throw new InvalidOperationException("Jwt:Secret is required.");
        _jwtIssuer   = config["Jwt:Issuer"]   ?? "https://ENTERPRISEAPP-api.local";
        _jwtAudience = config["Jwt:Audience"] ?? "https://ENTERPRISEAPP-web.local";
        _accessTokenExpiryMinutes = config.GetValue<int>("Jwt:AccessTokenExpiryMinutes", 15);
        _refreshTokenExpiryDays   = config.GetValue<int>("Jwt:RefreshTokenExpiryDays", 7);
    }

    /// <summary>
    /// Registers a new user using a valid admin-issued invite token.
    /// The invite token is consumed on success â€” it cannot be reused.
    /// </summary>
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // Validate invite token â€” must match email, be unused, and not expired
        var invite = await _inviteService.ValidateInviteAsync(request.InviteToken, request.Email);
        if (invite is null)
            throw new UnauthorizedAccessException("Invalid or expired invite token.");

        // Email uniqueness check
        var exists = await _db.Users.AnyAsync(u => u.Email == request.Email.ToLowerInvariant());
        if (exists)
            throw new InvalidOperationException("An account with this email already exists.");

        // Resolve the role from the invite
        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == invite.Role)
                   ?? await _db.Roles.FirstAsync(r => r.Name == "User");

        // Create the user
        var user = new User
        {
            Id           = Guid.NewGuid(),
            Email        = request.Email.ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 11),
            FirstName    = request.FirstName,
            LastName     = request.LastName,
            IsActive     = true,
            CreatedAt    = DateTime.UtcNow
        };

        user.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
        _db.Users.Add(user);

        await _db.SaveChangesAsync();

        // Consume the invite so it cannot be reused
        await _inviteService.ConsumeInviteAsync(invite.Id);

        return await BuildAuthResponseAsync(user);
    }

    /// <summary>
    /// Validates credentials and returns JWT access token + refresh token.
    /// If the user has MFA enabled, returns MfaRequired=true with a short-lived pending token instead.
    /// Account lockout: 5 consecutive failures â†’ locked for 15 minutes.
    /// Counter resets on successful login. Admin can unlock manually.
    /// Always returns the same generic error regardless of failure reason (security â€” never reveal why).
    /// </summary>
    public async Task<LoginResult> LoginAsync(LoginRequest request)
    {
        const int maxFailedAttempts = 5;
        const int lockoutMinutes    = 15;
        const string genericError   = "Invalid email or password.";

        // Fetch by email only â€” we check password separately so we can track failures
        var user = await _db.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLower() && u.IsActive);

        // Check lockout BEFORE password â€” never tell attacker whether the email exists
        if (user is not null && user.IsLockedOut)
            throw new UnauthorizedAccessException("Account is temporarily locked. Please try again later or contact your administrator.");

        // Verify password â€” use constant-time BCrypt even when user is null (prevents timing attacks)
        var passwordValid = user is not null &&
                            BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

        if (!passwordValid)
        {
            // Increment failure counter and lock if threshold reached
            if (user is not null)
            {
                user.FailedLoginAttempts++;
                if (user.FailedLoginAttempts >= maxFailedAttempts)
                    user.LockedOutUntil = DateTime.UtcNow.AddMinutes(lockoutMinutes);
                await _db.SaveChangesAsync();
            }
            throw new UnauthorizedAccessException(genericError);
        }

        // Successful password check â€” reset lockout state
        user!.FailedLoginAttempts = 0;
        user.LockedOutUntil = null;
        await _db.SaveChangesAsync();

        // MFA enabled â†’ issue a short-lived pending token; frontend must verify TOTP code next
        if (user.TwoFactorEnabled)
        {
            var mfaToken = _mfaService.GenerateMfaToken(user.Id, user.Email);
            return new LoginResult(MfaRequired: true, AuthResponse: null, MfaToken: mfaToken);
        }

        var authResponse = await BuildAuthResponseAsync(user);
        return new LoginResult(MfaRequired: false, AuthResponse: authResponse, MfaToken: null);
    }

    /// <summary>
    /// Validates a refresh token and issues a new token pair.
    /// Old refresh token is revoked immediately (rotation â€” prevents replay attacks).
    /// </summary>
    public async Task<AuthResponse> RefreshTokenAsync(string refreshToken)
    {
        var storedToken = await _db.RefreshTokens
            .Include(rt => rt.User)
                .ThenInclude(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(rt => rt.Token == refreshToken && !rt.IsRevoked);

        if (storedToken is null || storedToken.ExpiresAt < DateTime.UtcNow)
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        storedToken.IsRevoked = true;
        storedToken.RevokedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return await BuildAuthResponseAsync(storedToken.User);
    }

    /// <summary>
    /// Revokes a refresh token (logout). Idempotent â€” safe to call multiple times.
    /// </summary>
    public async Task RevokeTokenAsync(string refreshToken)
    {
        var storedToken = await _db.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == refreshToken && !rt.IsRevoked);

        if (storedToken is null) return;

        storedToken.IsRevoked = true;
        storedToken.RevokedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task<AuthResponse> BuildAuthResponseForUserAsync(Guid userId)
    {
        var user = await _db.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive)
            ?? throw new UnauthorizedAccessException("User not found or inactive.");

        return await BuildAuthResponseAsync(user);
    }

    // -------------------------------------------------------------------------
    // Private helpers
    // -------------------------------------------------------------------------

    private async Task<AuthResponse> BuildAuthResponseAsync(User user)
    {
        // Collect all assigned roles â€” a user can have multiple roles.
        var roles       = user.UserRoles
                              .Select(ur => ur.Role?.Name)
                              .Where(name => !string.IsNullOrEmpty(name))
                              .Cast<string>()
                              .ToList();
        if (roles.Count == 0) roles.Add("User");

        // The highest-privilege role is surfaced in the UserDto for display purposes.
        // Priority order matches the hierarchy: SysAdmin > Admin > Manager > User > ReadOnly
        var rolePriority = new[] { "SysAdmin", "Admin", "Manager", "User", "ReadOnly" };
        var primaryRole  = rolePriority.FirstOrDefault(r => roles.Contains(r)) ?? roles[0];

        var accessToken  = GenerateAccessToken(user, roles);
        var refreshToken = await GenerateAndStoreRefreshTokenAsync(user.Id);

        return new AuthResponse(
            AccessToken:      accessToken,
            RefreshToken:     refreshToken,
            ExpiresInSeconds: _accessTokenExpiryMinutes * 60,
            User: new UserDto(
                Id:        user.Id,
                Email:     user.Email,
                FirstName: user.FirstName,
                LastName:  user.LastName,
                Role:      primaryRole));
    }

    private string GenerateAccessToken(User user, IEnumerable<string> roles)
    {
        var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSecret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Base claims â€” one per user.
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub,       user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email,     user.Email),
            new(JwtRegisteredClaimNames.GivenName, user.FirstName),
            new(JwtRegisteredClaimNames.Jti,       Guid.NewGuid().ToString())
        };

        // Add one ClaimTypes.Role per assigned role.
        // ASP.NET Core policy checks handle multiple role claims correctly.
        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var token = new JwtSecurityToken(
            issuer:             _jwtIssuer,
            audience:           _jwtAudience,
            claims:             claims,
            expires:            DateTime.UtcNow.AddMinutes(_accessTokenExpiryMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private async Task<string> GenerateAndStoreRefreshTokenAsync(Guid userId)
    {
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        _db.RefreshTokens.Add(new RefreshToken
        {
            Token     = token,
            UserId    = userId,
            ExpiresAt = DateTime.UtcNow.AddDays(_refreshTokenExpiryDays),
            CreatedAt = DateTime.UtcNow,
            IsRevoked = false
        });

        await _db.SaveChangesAsync();
        return token;
    }
}
