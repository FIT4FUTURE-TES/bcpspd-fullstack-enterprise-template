namespace EnterpriseApp.Core.Service_Interfaces;

public interface IAuditLogService
{
    Task LogAsync(
        string action,
        string resource,
        bool success,
        Guid? userId = null,
        string? resourceId = null,
        string? ipAddress = null,
        string? userAgent = null,
        string? details = null,
        string severity = "Info",
        string? errorMessage = null);
}
