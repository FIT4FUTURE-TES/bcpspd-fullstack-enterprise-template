using EnterpriseApp.Core.DTOs.Auth;

namespace EnterpriseApp.Core.Service_Interfaces;

public interface IAuthService
{
    Task<LoginResult> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> RefreshTokenAsync(string refreshToken);
    Task RevokeTokenAsync(string refreshToken);

    /// <summary>
    /// Builds a full JWT AuthResponse for a known user by ID.
    /// Called by AuthController after MFA is verified â€” keeps MfaService dependency-free.
    /// </summary>
    Task<AuthResponse> BuildAuthResponseForUserAsync(Guid userId);
}
