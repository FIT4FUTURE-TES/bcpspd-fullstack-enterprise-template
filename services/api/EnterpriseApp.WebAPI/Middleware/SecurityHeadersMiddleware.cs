namespace EnterpriseApp.WebAPI.Middleware;

/// <summary>
/// Adds browser-level security headers to every HTTP response.
///
/// WHY: Without these, browsers have no instructions on how to protect themselves.
/// A malicious site could embed our app in a hidden iframe (clickjacking), a bad
/// file upload could be executed as a script (MIME sniffing), or injected scripts
/// could steal session tokens (XSS). These headers are the first line of browser defence.
///
/// GROWTH NOTE: The Content-Security-Policy (CSP) header will need updating as the
/// app grows. Any external resource added (Google Fonts, CDN, payment provider, maps)
/// must be whitelisted here. This is intentional â€” default-deny is the correct posture.
/// CSP values are loaded from config so they can differ per environment without
/// redeploying code.
/// </summary>
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _config;

    public SecurityHeadersMiddleware(RequestDelegate next, IConfiguration config)
    {
        _next   = next;
        _config = config;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var headers = context.Response.Headers;

        // Prevent embedding in iframes (clickjacking protection)
        headers["X-Frame-Options"] = "DENY";

        // Prevent browsers guessing content type â€” stops disguised script uploads
        headers["X-Content-Type-Options"] = "nosniff";

        // Control referrer info sent to third parties
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

        // Browser feature permissions:
        //   geolocation=(self)  â€” our own code may request location, third-party scripts cannot
        //   microphone=()       â€” no one can access the microphone (add back if we add voice features)
        //   camera=()           â€” no one can access the camera (add back if we add video features)
        headers["Permissions-Policy"] = "geolocation=(self), microphone=(), camera=()";

        // Content Security Policy â€” drives what browsers are allowed to load on our pages.
        // Loaded from config so it can be tightened per environment and extended
        // without a code change when new third-party services are added.
        var csp = _config["SecurityHeaders:ContentSecurityPolicy"]
            ?? "default-src 'self'; " +
               "script-src 'self'; " +
               "style-src 'self' 'unsafe-inline'; " +
               "img-src 'self' data: blob:; " +
               "font-src 'self'; " +
               "connect-src 'self'; " +
               "frame-ancestors 'none'";

        headers["Content-Security-Policy"] = csp;

        // HSTS â€” tells browsers to ALWAYS use HTTPS for the next year.
        // Only sent over HTTPS (browsers ignore it over plain HTTP).
        // includeSubDomains covers all subdomains (api., admin., etc.)
        if (context.Request.IsHttps)
            headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains; preload";

        // Remove the server identity header â€” don't advertise what we're running
        headers.Remove("Server");
        headers.Remove("X-Powered-By");

        await _next(context);
    }
}
