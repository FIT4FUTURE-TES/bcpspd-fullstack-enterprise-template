namespace EnterpriseApp.Core.DTOs.Auth;

public record LoginRequest(string Email, string Password);

public record RegisterRequest(string Email, string Password, string FirstName, string LastName, string InviteToken);

public record RefreshTokenRequest(string RefreshToken);

public record CreateInviteRequest(string Email, string Role = "User");

public record InviteResponse(string Token, string Email, string Role, DateTime ExpiresAt);

public record ForgotPasswordRequest(string Email);

public record ResetPasswordRequest(string Email, string Token, string NewPassword);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    int ExpiresInSeconds,
    UserDto User);

public record UserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string Role);

// â”€â”€ MFA â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

/// <summary>
/// Returned by LoginAsync when the user has MFA enabled.
/// The frontend should show a 6-digit code prompt then call POST /api/auth/mfa/verify.
/// MfaToken is short-lived (5 min) and cannot access any protected endpoint.
/// AuthResponse is null when MfaRequired is true, and vice versa.
/// </summary>
public record LoginResult(
    bool MfaRequired,
    AuthResponse? AuthResponse,
    string? MfaToken);           // short-lived pending-MFA JWT

/// <summary>Returned by POST /api/auth/mfa/setup â€” shown to user to scan QR code.</summary>
public record MfaSetupResponse(
    string QrCodeUri,            // otpauth:// URI â€” scan with any TOTP app
    string ManualEntryKey);      // base32 secret â€” type in manually if camera unavailable

/// <summary>POST /api/auth/mfa/confirm â€” proves the user scanned correctly before enabling.</summary>
public record MfaConfirmRequest(string Code);

/// <summary>POST /api/auth/mfa/verify â€” completes login when MFA is required.</summary>
public record MfaVerifyRequest(string MfaToken, string Code);
