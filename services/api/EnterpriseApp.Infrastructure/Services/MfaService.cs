using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EnterpriseApp.Core.DTOs.Auth;
using EnterpriseApp.Core.Service_Interfaces;
using EnterpriseApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using OtpNet;

namespace EnterpriseApp.Infrastructure.Services;

/// <summary>
/// TOTP MFA implementation using OtpNet (MIT, same algorithm as Google/Microsoft Authenticator).
///
/// Dependency graph (no circular deps):
///   AuthService  â†’ IMfaService  (GenerateMfaToken in LoginAsync)
///   MfaService   â†’ ApplicationDbContext, IConfiguration only
///   AuthController orchestrates: mfaService.ValidateMfaToken + ValidateTotpCodeAsync
///                                + authService.BuildAuthResponseForUserAsync
///
/// The TOTP algorithm (RFC 6238):
///   - Shared secret stored in the DB (base32-encoded)
///   - Combined with floor(unixTimestamp / 30) â†’ produces matching 6-digit code every 30 seconds
///   - Both authenticator app and this server compute independently â€” code never transmitted
/// </summary>
public class MfaService : IMfaService
{
    private const string MfaPendingClaim = "mfa_pending";
    private const string AppName         = "ENTERPRISEAPP";
    private const int    MfaTokenMinutes = 5;

    private readonly ApplicationDbContext _db;
    private readonly string _jwtSecret;
    private readonly string _jwtIssuer;

    public MfaService(ApplicationDbContext db, IConfiguration config)
    {
        _db        = db;
        _jwtSecret = config["Jwt:Secret"] ?? throw new InvalidOperationException("Jwt:Secret is required.");
        _jwtIssuer = config["Jwt:Issuer"]  ?? "https://ENTERPRISEAPP-api.local";
    }

    // -------------------------------------------------------------------------
    // Setup flow
    // -------------------------------------------------------------------------

    public async Task<MfaSetupResponse> SetupAsync(Guid userId)
    {
        var user = await _db.Users.FindAsync(userId)
                   ?? throw new InvalidOperationException("User not found.");

        // Generate a 160-bit (20-byte) cryptographically random secret
        var secretBytes  = KeyGeneration.GenerateRandomKey(20);
        var base32Secret = Base32Encoding.ToString(secretBytes);

        // Store secret â€” TwoFactorEnabled stays false until ConfirmSetupAsync succeeds
        user.MfaSecret        = base32Secret;
        user.TwoFactorEnabled = false;
        await _db.SaveChangesAsync();

        // Standard otpauth:// URI â€” scanned by any RFC 6238 authenticator app
        var qrUri = $"otpauth://totp/{Uri.EscapeDataString(AppName)}:{Uri.EscapeDataString(user.Email)}" +
                    $"?secret={base32Secret}&issuer={Uri.EscapeDataString(AppName)}&algorithm=SHA1&digits=6&period=30";

        return new MfaSetupResponse(QrCodeUri: qrUri, ManualEntryKey: base32Secret);
    }

    public async Task<bool> ConfirmSetupAsync(Guid userId, string code)
    {
        var user = await _db.Users.FindAsync(userId)
                   ?? throw new InvalidOperationException("User not found.");

        if (string.IsNullOrEmpty(user.MfaSecret))
            throw new InvalidOperationException("MFA setup not initiated. Call setup first.");

        if (!IsValidTotp(user.MfaSecret, code)) return false;

        user.TwoFactorEnabled = true;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task DisableMfaAsync(Guid userId)
    {
        var user = await _db.Users.FindAsync(userId)
                   ?? throw new InvalidOperationException("User not found.");

        user.TwoFactorEnabled = false;
        user.MfaSecret        = null;
        await _db.SaveChangesAsync();
    }

    // -------------------------------------------------------------------------
    // Pending-MFA token (issued after password check, before TOTP check)
    // -------------------------------------------------------------------------

    public string GenerateMfaToken(Guid userId, string email)
    {
        var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSecret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,   userId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString()),
            new Claim(MfaPendingClaim, "true")       // distinguishes this from normal access tokens
        };

        var token = new JwtSecurityToken(
            issuer:             _jwtIssuer,
            audience:           _jwtIssuer,           // narrow audience â€” this server only
            claims:             claims,
            expires:            DateTime.UtcNow.AddMinutes(MfaTokenMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public Guid? ValidateMfaToken(string mfaToken)
    {
        try
        {
            var key     = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSecret));
            var handler = new JwtSecurityTokenHandler();

            var principal = handler.ValidateToken(mfaToken, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey         = key,
                ValidateIssuer           = true,
                ValidIssuer              = _jwtIssuer,
                ValidateAudience         = true,
                ValidAudience            = _jwtIssuer,
                ValidateLifetime         = true,
                ClockSkew                = TimeSpan.FromSeconds(30)
            }, out _);

            // Reject normal access tokens â€” must carry the mfa_pending claim
            if (principal.FindFirst(MfaPendingClaim)?.Value != "true") return null;

            var sub = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            return Guid.TryParse(sub, out var userId) ? userId : null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> ValidateTotpCodeAsync(Guid userId, string code)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null || !user.TwoFactorEnabled || string.IsNullOrEmpty(user.MfaSecret))
            return false;

        return IsValidTotp(user.MfaSecret, code);
    }

    // -------------------------------------------------------------------------
    // Private helpers
    // -------------------------------------------------------------------------

    private static bool IsValidTotp(string base32Secret, string code)
    {
        code = code.Replace(" ", "").Trim();
        if (code.Length != 6 || !code.All(char.IsDigit)) return false;

        var secretBytes = Base32Encoding.ToBytes(base32Secret);
        var totp        = new Totp(secretBytes);

        // VerificationWindow(2,2) = Â±60 seconds tolerance for phone clock drift â€” industry standard
        return totp.VerifyTotp(code, out _, new VerificationWindow(previous: 2, future: 2));
    }
}
