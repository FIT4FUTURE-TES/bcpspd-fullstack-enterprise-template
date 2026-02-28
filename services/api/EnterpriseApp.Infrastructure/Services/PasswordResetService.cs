using System.Security.Cryptography;
using System.Text;
using EnterpriseApp.Core.DTOs.Auth;
using EnterpriseApp.Core.Entities;
using EnterpriseApp.Core.Service_Interfaces;
using EnterpriseApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseApp.Infrastructure.Services;

public class PasswordResetService(ApplicationDbContext db) : IPasswordResetService
{
    private const int TokenExpiryMinutes = 60;

    public async Task<string?> CreateResetTokenAsync(string email)
    {
        var user = await db.Users.FirstOrDefaultAsync(u =>
            u.Email == email.ToLowerInvariant() && u.IsActive);

        // Return null silently â€” never confirm whether an email exists (security)
        if (user is null) return null;

        // Invalidate any existing unused tokens for this user
        var existing = await db.PasswordResetTokens
            .Where(t => t.UserId == user.Id && t.UsedAt == null)
            .ToListAsync();
        db.PasswordResetTokens.RemoveRange(existing);

        // Generate new token
        var rawToken  = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var tokenHash = Hash(rawToken);

        db.PasswordResetTokens.Add(new PasswordResetToken
        {
            Id        = Guid.NewGuid(),
            UserId    = user.Id,
            TokenHash = tokenHash,
            ExpiresAt = DateTime.UtcNow.AddMinutes(TokenExpiryMinutes),
            CreatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
        return rawToken;
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest request)
    {
        var tokenHash = Hash(request.Token);

        var resetToken = await db.PasswordResetTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t =>
                t.TokenHash      == tokenHash &&
                t.User!.Email    == request.Email.ToLowerInvariant() &&
                t.UsedAt         == null &&
                t.ExpiresAt      > DateTime.UtcNow);

        if (resetToken is null)
            throw new UnauthorizedAccessException("Invalid or expired reset token.");

        // Update password and consume token atomically
        resetToken.User!.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword, workFactor: 11);
        resetToken.User.UpdatedAt     = DateTime.UtcNow;
        resetToken.UsedAt             = DateTime.UtcNow;

        // Revoke all refresh tokens â€” forces re-login with new password
        var refreshTokens = await db.RefreshTokens
            .Where(rt => rt.UserId == resetToken.UserId && !rt.IsRevoked)
            .ToListAsync();
        foreach (var rt in refreshTokens)
        {
            rt.IsRevoked = true;
            rt.RevokedAt = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();
    }

    private static string Hash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
