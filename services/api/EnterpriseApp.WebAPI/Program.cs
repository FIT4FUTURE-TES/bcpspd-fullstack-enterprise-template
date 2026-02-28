using Serilog;
using Serilog.Formatting.Json;
using Prometheus;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using FluentValidation;
using FluentValidation.AspNetCore;
using EnterpriseApp.WebAPI.Middleware;
using EnterpriseApp.WebAPI.Validators;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Asp.Versioning;
using EnterpriseApp.Core.Authorization;
using EnterpriseApp.Core.Service_Interfaces;
using EnterpriseApp.Infrastructure.Data;
using EnterpriseApp.WebAPI.DependencyInjection;

// Bootstrap logger captures startup errors before full Serilog config loads
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(new JsonFormatter())
    .CreateBootstrapLogger();

try
{

var builder = WebApplication.CreateBuilder(args);

// =========================================================================
// SERILOG â€” replaces default Microsoft logging
// Full config is driven by appsettings.json "Serilog" section.
// =========================================================================
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

// =========================================================================
// OPENTELEMETRY â€” distributed tracing exported to Jaeger
// Instruments every HTTP request and outbound HTTP call.
// TraceId/SpanId in Serilog logs link directly to Jaeger traces.
// =========================================================================
var otelEndpoint = builder.Configuration["OpenTelemetry:Endpoint"] ?? "http://jaeger:4317";
var otelServiceName = builder.Configuration["OpenTelemetry:ServiceName"] ?? "EnterpriseApp.WebAPI";

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService(otelServiceName))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation(options =>
        {
            // Skip noise â€” health and metrics endpoints don't need traces
            options.Filter = ctx =>
                !ctx.Request.Path.StartsWithSegments("/health") &&
                !ctx.Request.Path.StartsWithSegments("/metrics");
        })
        .AddHttpClientInstrumentation()
        .AddOtlpExporter(options =>
        {
            options.Endpoint = new Uri(otelEndpoint);
        }));

// =========================================================================
// DATA PROTECTION â€” persists encryption keys across container restarts
// Without this, every restart invalidates all refresh tokens and sessions.
// Keys are stored in a Docker volume so they survive container recreation.
// =========================================================================
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new System.IO.DirectoryInfo("/app/keys"))
    .SetApplicationName("EnterpriseApp");

// =========================================================================
// HEALTH CHECKS
// /health/live  â€” liveness:  is the process alive? (no external deps)
// /health/ready â€” readiness: can it serve traffic? (checks all dependencies)
// Used by Docker healthcheck, load balancers, and future Kubernetes probes.
// =========================================================================
var pgConnection  = builder.Configuration.GetConnectionString("PostgreSqlConnection")!;
var redisConnection = builder.Configuration.GetConnectionString("RedisConnection") ?? "redis:6379,password=changeme456";

builder.Services.AddHealthChecks()
    .AddNpgSql(pgConnection,   name: "postgres", tags: ["ready"])
    .AddRedis(redisConnection, name: "redis",    tags: ["ready"])
    .AddUrlGroup(new Uri("http://minio:9000/minio/health/live"),
                 name: "minio", tags: ["ready"]);

// =========================================================================
// RATE LIMITING (built-in .NET 8 â€” no extra package required)
// Protects auth endpoints from brute-force and credential-stuffing attacks.
// Currently in-memory (correct for single instance).
// To go distributed when scaling: swap AddFixedWindowLimiter â†’ AddRedisFixedWindowLimiter
// and add RedisRateLimiting 1.2.1 package â€” all policies and attributes stay identical.
// =========================================================================
builder.Services.AddRateLimiter(options =>
{
    // Return 429 Too Many Requests with a Retry-After header
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.Headers["Retry-After"] = "60";
        await context.HttpContext.Response.WriteAsync(
            "{\"message\":\"Too many requests. Please wait before trying again.\"}",
            cancellationToken);
    };

    // AUTH policy â€” strict: 10 attempts per minute per IP on login/register/forgot-password
    // Attacker is capped at 14,400 guesses/day per IP â€” practically useless against any real password
    options.AddFixedWindowLimiter("auth", limiterOptions =>
    {
        limiterOptions.PermitLimit         = 10;
        limiterOptions.Window              = TimeSpan.FromMinutes(1);
        limiterOptions.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit          = 0; // No queuing â€” reject immediately when limit hit
    });

    // GENERAL policy â€” generous: 300 requests per minute per IP for all other endpoints
    // Prevents API scraping and DoS while being invisible to legitimate users
    options.AddFixedWindowLimiter("general", limiterOptions =>
    {
        limiterOptions.PermitLimit         = 300;
        limiterOptions.Window              = TimeSpan.FromMinutes(1);
        limiterOptions.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit          = 0;
    });
});

// =========================================================================
// CONTROLLERS & API VERSIONING
// =========================================================================
builder.Services.AddControllers();

// FluentValidation â€” auto-validates request DTOs, returns 400 with field errors
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});

// =========================================================================
// SWAGGER / OPENAPI
// =========================================================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ENTERPRISEAPP-TES-API", Version = "v1" });
    // JWT support in Swagger UI
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header. Example: 'Bearer {token}'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// =========================================================================
// CORS
// Allowed origins are configured in appsettings.json so they can differ
// per environment (dev / staging / production) without code changes.
// =========================================================================
var allowedOrigins = builder.Configuration.GetValue<string>("Cors:AllowedOrigins")
    ?? "http://localhost:4200,http://localhost:80";

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin", policy =>
    {
        policy.WithOrigins(allowedOrigins.Split(',', StringSplitOptions.RemoveEmptyEntries))
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// =========================================================================
// DATABASE CONNECTIONS
// PostgreSQL is the required primary database.
// SQL Server and Firebase are optional â€” only registered when a real
// connection string is present. This keeps the API bootable while you
// incrementally add more database backends as the project grows.
// =========================================================================
var postgreConnectionString = builder.Configuration.GetConnectionString("PostgreSqlConnection")
    ?? throw new InvalidOperationException("PostgreSQL connection string 'PostgreSqlConnection' is required.");

var sqlServerConnectionString = builder.Configuration.GetConnectionString("SqlServerConnection");
var firebaseProjectId = builder.Configuration.GetConnectionString("FirebaseProjectId");

builder.Services.AddApplicationServices(
    sqlServerConnectionString,
    postgreConnectionString,
    firebaseProjectId,
    builder.Configuration);

// =========================================================================
// JWT AUTHENTICATION
// Validates the Bearer token on every protected request.
// Secret and settings come from appsettings.json / environment variables.
// =========================================================================
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("Jwt:Secret is required.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme    = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer           = true,
        ValidateAudience         = true,
        ValidateLifetime         = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer              = builder.Configuration["Jwt:Issuer"],
        ValidAudience            = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey         = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                                       System.Text.Encoding.UTF8.GetBytes(jwtSecret)),
        ClockSkew                = TimeSpan.Zero // No grace period â€” tokens expire exactly on time
    };
});

// =========================================================================
// AUTHORIZATION POLICIES
// Hierarchy: SysAdmin > Admin > Manager > User > ReadOnly
// Each policy includes all roles at that level and above.
// Applied to controllers via [Authorize(Policy = AppPolicies.XXX)].
// =========================================================================
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AppPolicies.SysAdminOnly, policy =>
        policy.RequireRole("SysAdmin"));

    options.AddPolicy(AppPolicies.AdminPlus, policy =>
        policy.RequireRole("SysAdmin", "Admin"));

    options.AddPolicy(AppPolicies.ManagerPlus, policy =>
        policy.RequireRole("SysAdmin", "Admin", "Manager"));

    options.AddPolicy(AppPolicies.UserPlus, policy =>
        policy.RequireRole("SysAdmin", "Admin", "Manager", "User"));

    options.AddPolicy(AppPolicies.ReadOnlyPlus, policy =>
        policy.RequireRole("SysAdmin", "Admin", "Manager", "User", "ReadOnly"));
});

// =========================================================================
// BUILD
// =========================================================================
var app = builder.Build();

// =========================================================================
// HTTP PIPELINE â€” ORDER IS CRITICAL (ASP.NET Core processes these in order)
// 1. Swagger (dev only)
// 2. HTTPS redirect
// 3. CORS  â€” must come before auth so preflight OPTIONS requests are handled
// 4. Authentication â€” validates the JWT token
// 5. Authorization  â€” checks permissions/roles
// 6. Controllers
// 7. Health endpoint (anonymous, outside controller pipeline)
// =========================================================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "ENTERPRISEAPP-TES-API v1"));
}

// NGINX handles TLS termination â€” only redirect to HTTPS when running outside a container
if (!app.Environment.IsProduction() || string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER")))
    app.UseHttpsRedirection();
app.UseMiddleware<SecurityHeadersMiddleware>(); // Must be first â€” sets security headers on every response
app.UseMiddleware<CorrelationIdMiddleware>(); // Tags every log line with a unique request ID
app.UseRateLimiter(); // Enforce rate limits before any auth processing
app.UseMetricServer();   // Exposes /metrics for Prometheus scraping
app.UseHttpMetrics();    // Tracks HTTP request duration, count, status codes
app.UseSerilogRequestLogging(options =>
{
    // Structured log per request: method, path, status, elapsed ms
    options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
        diagnosticContext.Set("UserName", httpContext.User?.Identity?.Name ?? "anonymous");
    };
});
app.UseCors("AllowSpecificOrigin");
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<AuditMiddleware>(); // Logs every authenticated request to AuditLogs table
app.MapControllers();

// Health endpoints
// /health/live  â€” liveness (process up, no dependency checks)
// /health/ready â€” readiness (postgres + redis + minio all reachable)
app.MapHealthChecks("/health/live", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = _ => false, // no checks â€” just confirms the process is alive
    ResponseWriter = WriteHealthResponse
}).AllowAnonymous();

app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = WriteHealthResponse
}).AllowAnonymous();

// Keep /health as an alias for liveness (Docker healthcheck uses this)
app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = _ => false,
    ResponseWriter = WriteHealthResponse
}).AllowAnonymous();

// Initialise database â€” applies pending migrations and sets admin password on first run.
await DbInitializer.InitialiseAsync(app.Services, app.Logger);

// Ensure MinIO bucket exists before accepting file upload requests.
using (var scope = app.Services.CreateScope())
{
    var fileSvc = scope.ServiceProvider.GetRequiredService<IFileStorageService>();
    await fileSvc.EnsureBucketExistsAsync();
}

app.Run();

// Writes a structured JSON health response with individual check statuses
static Task WriteHealthResponse(HttpContext ctx, Microsoft.Extensions.Diagnostics.HealthChecks.HealthReport report)
{
    ctx.Response.ContentType = "application/json";
    var result = System.Text.Json.JsonSerializer.Serialize(new
    {
        status    = report.Status.ToString(),
        timestamp = DateTime.UtcNow,
        checks    = report.Entries.Select(e => new
        {
            name        = e.Key,
            status      = e.Value.Status.ToString(),
            description = e.Value.Description,
            duration    = e.Value.Duration.TotalMilliseconds
        })
    });
    return ctx.Response.WriteAsync(result);
}

}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

// Exposes the implicit Program class to the integration test project.
// Required for WebApplicationFactory<Program> to work.
public partial class Program { }

