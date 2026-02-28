using Serilog.Context;

namespace EnterpriseApp.WebAPI.Middleware;

/// <summary>
/// Assigns a unique Correlation ID to every incoming request.
/// - Reads X-Correlation-ID from the request header if the caller provides one.
/// - Generates a new GUID if none is present.
/// - Pushes the ID into Serilog's LogContext so every log line for this request includes it.
/// - Echoes the ID back in the response header so clients can reference it.
/// </summary>
public class CorrelationIdMiddleware(RequestDelegate next)
{
    private const string HeaderName = "X-Correlation-ID";

    public async Task InvokeAsync(HttpContext context)
    {
        // Use caller-supplied ID or generate a new compact one
        var correlationId = context.Request.Headers[HeaderName].FirstOrDefault()
                            ?? Guid.NewGuid().ToString("N")[..16];

        // Make it available to controllers and services via HttpContext
        context.Items[HeaderName] = correlationId;

        // Echo it back so the frontend/caller can reference it in support requests
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        // Push into Serilog LogContext â€” every log line in this request gets the ID
        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next(context);
        }
    }
}
