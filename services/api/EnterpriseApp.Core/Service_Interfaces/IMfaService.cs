using EnterpriseApp.Core.DTOs.Auth;

namespace EnterpriseApp.Core.Service_Interfaces;

/// <summary>
/// TOTP-based Multi-Factor Authentication service.
/// Handles only MFA concerns â€” token building is AuthService's responsibility.
/// This keeps dependencies one-directional: AuthService â†’ IMfaService (never circular).
///
/// Setup flow (user in profile settings):
///   1. SetupAsync         â†’ generate secret, return QR code URI
///   2. ConfirmSetupAsync  â†’ user enters first code â†’ enables MFA
///
/// Login flow (user has MFA enabled):
///   1. AuthService.LoginAsync returns LoginResult { MfaRequired=true, MfaToken }
///   2. Frontend shows 6-digit prompt
///   3. AuthController: ValidateMfaToken + ValidateTotpCodeAsync â†’ then authService.BuildAuthResponseForUserAsync
///
/// Disable flow: DisableMfaAsync clears the secret and flag.
/// </summary>
public interface IMfaService
{
    /// <summary>Generates a new secret and QR code URI. MFA not yet enabled until ConfirmSetupAsync succeeds.</summary>
    Task<MfaSetupResponse> SetupAsync(Guid userId);

    /// <summary>Validates first TOTP code. On success, enables TwoFactorEnabled = true.</summary>
    Task<bool> ConfirmSetupAsync(Guid userId, string code);

    /// <summary>Disables MFA and clears the stored secret.</summary>
    Task DisableMfaAsync(Guid userId);

    /// <summary>Generates a short-lived (5 min) pending-MFA JWT. No role claims â€” cannot access protected endpoints.</summary>
    string GenerateMfaToken(Guid userId, string email);

    /// <summary>Validates a pending-MFA JWT. Returns userId if valid, null if expired or tampered.</summary>
    Guid? ValidateMfaToken(string mfaToken);

    /// <summary>Validates a TOTP code against the user's stored secret. Returns false if wrong or MFA not set up.</summary>
    Task<bool> ValidateTotpCodeAsync(Guid userId, string code);
}
