using System.Security.Cryptography;
using System.Text;
using EnterpriseApp.Core.DTOs.Auth;
using EnterpriseApp.Core.Entities;
using EnterpriseApp.Core.Service_Interfaces;
using EnterpriseApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseApp.Infrastructure.Services;

public class InviteService(ApplicationDbContext db) : IInviteService
{
    private const int InviteExpiryHours = 48;

    public async Task<InviteResponse> CreateInviteAsync(CreateInviteRequest request, Guid createdById)
    {
        // Generate a cryptographically random 32-byte token
        var rawToken  = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var tokenHash = Hash(rawToken);

        var invite = new InviteToken
        {
            Id          = Guid.NewGuid(),
            TokenHash   = tokenHash,
            Email       = request.Email.ToLowerInvariant(),
            Role        = request.Role,
            ExpiresAt   = DateTime.UtcNow.AddHours(InviteExpiryHours),
            CreatedById = createdById,
            CreatedAt   = DateTime.UtcNow
        };

        db.InviteTokens.Add(invite);
        await db.SaveChangesAsync();

        return new InviteResponse(rawToken, invite.Email, invite.Role, invite.ExpiresAt);
    }

    public async Task<InviteToken?> ValidateInviteAsync(string rawToken, string email)
    {
        var tokenHash = Hash(rawToken);

        return await db.InviteTokens.FirstOrDefaultAsync(t =>
            t.TokenHash == tokenHash &&
            t.Email     == email.ToLowerInvariant() &&
            t.UsedAt    == null &&
            t.ExpiresAt > DateTime.UtcNow);
    }

    public async Task ConsumeInviteAsync(Guid inviteId)
    {
        var invite = await db.InviteTokens.FindAsync(inviteId);
        if (invite is null) return;

        invite.UsedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    private static string Hash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
