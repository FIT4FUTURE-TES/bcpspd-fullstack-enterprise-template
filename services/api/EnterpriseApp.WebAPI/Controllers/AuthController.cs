using EnterpriseApp.Core.DTOs.Auth;
using EnterpriseApp.Core.Service_Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace EnterpriseApp.WebAPI.Controllers;

/// <summary>
/// Authentication endpoints.
/// POST /api/auth/login            â€” login with email + password, receive tokens
/// POST /api/auth/register         â€” register using an admin-issued invite token
/// POST /api/auth/refresh          â€” exchange refresh token for new token pair
/// POST /api/auth/logout           â€” revoke refresh token
/// GET  /api/auth/me               â€” return current user profile (requires valid JWT)
/// POST /api/auth/forgot-password  â€” request a password reset token
/// POST /api/auth/reset-password   â€” reset password using a valid token
/// </summary>
[ApiController]
[Route("api/auth")]
[EnableRateLimiting("auth")] // 10 requests/minute per IP â€” applies to all auth endpoints
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IPasswordResetService _passwordResetService;
    private readonly IEmailService _emailService;
    private readonly IMfaService _mfaService;

    public AuthController(
        IAuthService authService,
        IPasswordResetService passwordResetService,
        IEmailService emailService,
        IMfaService mfaService)
    {
        _authService          = authService;
        _passwordResetService = passwordResetService;
        _emailService         = emailService;
        _mfaService           = mfaService;
    }

    /// <summary>
    /// Register a new user using an admin-issued invite token.
    /// The token is single-use and expires after 48 hours.
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        try
        {
            var response = await _authService.RegisterAsync(request);
            return CreatedAtAction(nameof(Me), response);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Login with email and password.
    /// Returns a JWT access token (short-lived) and a refresh token (long-lived).
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var result = await _authService.LoginAsync(request);

            // MFA enabled â€” return pending token; frontend must call /mfa/verify next
            if (result.MfaRequired)
                return Ok(new { mfaRequired = true, mfaToken = result.MfaToken });

            return Ok(result.AuthResponse);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Exchange a valid refresh token for a new access token + refresh token pair.
    /// Old refresh token is revoked immediately (token rotation).
    /// </summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
    {
        try
        {
            var response = await _authService.RefreshTokenAsync(request.RefreshToken);
            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Logout â€” revokes the refresh token so it cannot be used again.
    /// Access token expires naturally (short TTL makes this acceptable).
    /// </summary>
    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request)
    {
        await _authService.RevokeTokenAsync(request.RefreshToken);
        return Ok(new { message = "Logged out successfully." });
    }

    /// <summary>
    /// Returns the current user's profile from the JWT claims.
    /// Use this to verify the token is valid after page reload.
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        var userId    = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                     ?? User.FindFirst("sub")?.Value;
        var email     = User.FindFirst("email")?.Value;
        var firstName = User.FindFirst("given_name")?.Value;

        // Collect all roles from the token (user may have multiple)
        var roles = User.FindAll(System.Security.Claims.ClaimTypes.Role)
                        .Select(c => c.Value)
                        .ToList();

        return Ok(new { userId, email, firstName, roles });
    }

    /// <summary>
    /// Requests a password reset token for the given email.
    /// Always returns 200 â€” never reveals whether the email exists (security).
    /// In dev: token is returned in the response body.
    /// In production: replace with email delivery.
    /// </summary>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        var token = await _passwordResetService.CreateResetTokenAsync(request.Email);

        // Only send email if the user exists (token is non-null).
        // We still return the SAME response either way â€” never reveal whether the email is registered.
        if (!string.IsNullOrEmpty(token))
        {
            // Fire-and-forget with structured logging; failure logged by MailKitEmailService.
            _ = Task.Run(() => _emailService.SendPasswordResetEmailAsync(request.Email, "User", token));
        }

        return Ok(new { message = "If that email is registered you will receive a password reset link." });
    }

    /// <summary>
    /// Resets the user's password using a valid reset token.
    /// All existing refresh tokens are revoked â€” forces re-login with new password.
    /// </summary>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        try
        {
            await _passwordResetService.ResetPasswordAsync(request);
            return Ok(new { message = "Password reset successfully. Please log in with your new password." });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    // â”€â”€ MFA endpoints â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    /// <summary>
    /// Initiates MFA setup for the authenticated user.
    /// Returns a QR code URI (scan with any TOTP app) and a manual entry key.
    /// MFA is NOT yet active â€” call /mfa/confirm with the first code to enable it.
    /// </summary>
    [HttpPost("mfa/setup")]
    [Authorize]
    public async Task<IActionResult> MfaSetup()
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var response = await _mfaService.SetupAsync(userId.Value);
        return Ok(response);
    }

    /// <summary>
    /// Confirms MFA setup by validating the user's first TOTP code.
    /// This proves the QR code was scanned correctly before MFA is activated.
    /// </summary>
    [HttpPost("mfa/confirm")]
    [Authorize]
    public async Task<IActionResult> MfaConfirm([FromBody] MfaConfirmRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var success = await _mfaService.ConfirmSetupAsync(userId.Value, request.Code);
        if (!success)
            return BadRequest(new { message = "Invalid code. Please check your authenticator app and try again." });

        return Ok(new { message = "MFA enabled successfully. You will be prompted for a code on every login." });
    }

    /// <summary>
    /// Verifies a TOTP code during login (step 2 when MFA is required).
    /// Requires the mfaToken returned by /login (valid for 5 minutes).
    /// Returns full JWT tokens on success â€” same response as a normal login.
    /// </summary>
    [HttpPost("mfa/verify")]
    [AllowAnonymous]
    public async Task<IActionResult> MfaVerify([FromBody] MfaVerifyRequest request)
    {
        var userId = _mfaService.ValidateMfaToken(request.MfaToken);
        if (userId is null)
            return Unauthorized(new { message = "MFA session expired. Please log in again." });

        var codeValid = await _mfaService.ValidateTotpCodeAsync(userId.Value, request.Code);
        if (!codeValid)
            return Unauthorized(new { message = "Invalid authentication code." });

        try
        {
            var authResponse = await _authService.BuildAuthResponseForUserAsync(userId.Value);
            return Ok(authResponse);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Disables MFA for the authenticated user and clears their stored secret.
    /// </summary>
    [HttpPost("mfa/disable")]
    [Authorize]
    public async Task<IActionResult> MfaDisable()
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        await _mfaService.DisableMfaAsync(userId.Value);
        return Ok(new { message = "MFA disabled." });
    }

    // â”€â”€ Private helpers â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    private Guid? GetCurrentUserId()
    {
        var sub = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
               ?? User.FindFirst("sub")?.Value;
        return Guid.TryParse(sub, out var id) ? id : null;
    }
}
