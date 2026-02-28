using EnterpriseApp.Core.Entities;
using EnterpriseApp.Core.Service_Interfaces;
using EnterpriseApp.Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace EnterpriseApp.Infrastructure.Services;

public class AuditLogService(ApplicationDbContext db, ILogger<AuditLogService> logger) : IAuditLogService
{
    public async Task LogAsync(
        string action,
        string resource,
        bool success,
        Guid? userId = null,
        string? resourceId = null,
        string? ipAddress = null,
        string? userAgent = null,
        string? details = null,
        string severity = "Info",
        string? errorMessage = null)
    {
        try
        {
            var entry = new AuditLog
            {
                Id           = Guid.NewGuid(),
                UserId       = userId,
                Action       = action,
                Resource     = resource,
                ResourceId   = resourceId,
                Timestamp    = DateTime.UtcNow,
                IpAddress    = ipAddress,
                UserAgent    = userAgent?[..Math.Min(userAgent.Length, 500)],
                Details      = details,
                Severity     = severity,
                Success      = success,
                ErrorMessage = errorMessage
            };

            db.AuditLogs.Add(entry);
            await db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            // Never let audit logging break the main request flow
            logger.LogError(ex, "Failed to write audit log entry for action {Action} on {Resource}", action, resource);
        }
    }
}
