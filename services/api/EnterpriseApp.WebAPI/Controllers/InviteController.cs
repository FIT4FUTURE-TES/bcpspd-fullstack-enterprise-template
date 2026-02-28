using EnterpriseApp.Core.Authorization;
using EnterpriseApp.Core.DTOs.Auth;
using EnterpriseApp.Core.Service_Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseApp.WebAPI.Controllers;

/// <summary>
/// Manages admin-issued invite tokens for invite-only registration.
/// POST /api/v1/invites â€” Admin creates an invite for a specific email + role
/// </summary>
[ApiController]
[Route("api/v1/invites")]
[Authorize(Policy = AppPolicies.AdminPlus)]
public class InviteController(IInviteService inviteService) : ControllerBase
{
    /// <summary>
    /// Creates a one-time invite token for the specified email and role.
    /// Token expires in 48 hours. Send the returned token to the user out-of-band.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateInvite([FromBody] CreateInviteRequest request)
    {
        var createdByIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(createdByIdStr, out var createdById))
            return Unauthorized();

        var response = await inviteService.CreateInviteAsync(request, createdById);
        return Ok(response);
    }
}
