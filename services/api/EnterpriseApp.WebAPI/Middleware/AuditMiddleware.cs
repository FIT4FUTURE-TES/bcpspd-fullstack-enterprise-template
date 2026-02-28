using EnterpriseApp.Core.Service_Interfaces;
using System.Diagnostics;

namespace EnterpriseApp.WebAPI.Middleware;

/// <summary>
/// Records every authenticated HTTP request to the AuditLogs table.
/// Skipped for health, metrics, and anonymous endpoints to reduce noise.
/// </summary>
public class AuditMiddleware(RequestDelegate next)
{
    private static readonly HashSet<string> _skipPaths =
    [
        "/health", "/health/live", "/health/ready", "/metrics", "/swagger"
    ];

    public async Task InvokeAsync(HttpContext context, IAuditLogService auditLog)
    {
        // Only audit authenticated requests â€” skip noise paths
        var path = context.Request.Path.Value ?? string.Empty;
        var isSkipped = _skipPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase));

        if (isSkipped || !context.User.Identity?.IsAuthenticated == true)
        {
            await next(context);
            return;
        }

        var sw = Stopwatch.StartNew();
        await next(context);
        sw.Stop();

        var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var action = $"{context.Request.Method} {context.Response.StatusCode}";
        var success = context.Response.StatusCode < 400;
        var severity = context.Response.StatusCode >= 500 ? "Error"
                     : context.Response.StatusCode >= 400 ? "Warning"
                     : "Info";

        _ = auditLog.LogAsync(
            action:      action,
            resource:    path,
            success:     success,
            userId:      userId != null ? Guid.TryParse(userId, out var uid) ? uid : null : null,
            ipAddress:   context.Connection.RemoteIpAddress?.ToString(),
            userAgent:   context.Request.Headers.UserAgent.ToString(),
            details:     $"{{\"durationMs\":{sw.ElapsedMilliseconds},\"correlationId\":\"{context.Items["X-Correlation-ID"]}\"}}",
            severity:    severity,
            errorMessage: success ? null : $"HTTP {context.Response.StatusCode}");
    }
}
