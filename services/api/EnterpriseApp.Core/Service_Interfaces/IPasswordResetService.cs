using EnterpriseApp.Core.DTOs.Auth;

namespace EnterpriseApp.Core.Service_Interfaces;

public interface IPasswordResetService
{
    /// <summary>
    /// Generates a password reset token for the given email.
    /// Returns the raw token (to be sent to user out-of-band).
    /// Returns null silently if the email is not found â€” never reveal whether an email exists.
    /// </summary>
    Task<string?> CreateResetTokenAsync(string email);

    /// <summary>
    /// Validates token + email, updates password, and consumes the token.
    /// Throws UnauthorizedAccessException if token is invalid/expired/used.
    /// </summary>
    Task ResetPasswordAsync(ResetPasswordRequest request);
}
