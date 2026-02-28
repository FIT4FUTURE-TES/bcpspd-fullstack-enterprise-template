using EnterpriseApp.Core.DTOs.Auth;
using EnterpriseApp.Core.Entities;

namespace EnterpriseApp.Core.Service_Interfaces;

public interface IInviteService
{
    /// <summary>Creates a one-time invite token for the given email + role.</summary>
    Task<InviteResponse> CreateInviteAsync(CreateInviteRequest request, Guid createdById);

    /// <summary>
    /// Validates the raw token against the stored hash and the supplied email.
    /// Returns the InviteToken record if valid, null if invalid/expired/used.
    /// </summary>
    Task<InviteToken?> ValidateInviteAsync(string rawToken, string email);

    /// <summary>Marks the invite as consumed so it cannot be reused.</summary>
    Task ConsumeInviteAsync(Guid inviteId);
}
