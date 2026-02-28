using Microsoft.Extensions.DependencyInjection;
using EnterpriseApp.Infrastructure.Repositories;
using EnterpriseApp.Infrastructure.Services;
using EnterpriseApp.Application.Services;
using EnterpriseApp.Core.Interfaces;
using EnterpriseApp.Core.Service_Interfaces;
using EnterpriseApp.Core.Settings;
using Microsoft.Extensions.DependencyInjection.Extensions;
using EnterpriseApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Minio;

namespace EnterpriseApp.WebAPI.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers all application services, repositories and database connections.
        ///
        /// Architecture note:
        /// PostgreSQL is the required primary database (auth, core business data).
        /// SQL Server and Firebase are optional â€” registered only when connection
        /// strings are provided. This allows the API to run with just PostgreSQL
        /// while you incrementally add other backends as the project grows.
        ///
        /// Repositories are keyed by database type, so any controller or service
        /// can request a specific backend by key, or use the default (PostgreSQL).
        /// </summary>
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            string? sqlServerConnectionString,
            string postgreConnectionString,
            string? firebaseProjectId,
            IConfiguration configuration)
        {
            // =========================================================================
            // 1. ENTITY FRAMEWORK CORE (primary ORM â€” auth, RBAC, migrations)
            // =========================================================================
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(postgreConnectionString));

            // =========================================================================
            // 2. CONNECTION FACTORIES & CLIENTS
            // Keyed registrations â€” each factory/client is only created when requested.
            // =========================================================================

            // PostgreSQL (always available)
            services.AddKeyedScoped<IConnectionFactory>("PostgreSqlFactory", (provider, key) =>
                new PostgresConnectionFactory(postgreConnectionString));

            // SQL Server (optional â€” only registered when connection string is configured)
            if (!string.IsNullOrWhiteSpace(sqlServerConnectionString)
                && !sqlServerConnectionString.StartsWith("Your_"))
            {
                services.AddKeyedScoped<IConnectionFactory>("SqlServerFactory", (provider, key) =>
                    new SqlConnectionFactory(sqlServerConnectionString));
            }

            // Firebase (optional â€” only registered when project ID is configured)
            if (!string.IsNullOrWhiteSpace(firebaseProjectId)
                && !firebaseProjectId.StartsWith("your-"))
            {
                services.AddKeyedSingleton<IFirebaseClient>("FirebaseClient", (provider, key) =>
                    new FirebaseConnectionClient(firebaseProjectId));
            }

            // =========================================================================
            // 3. REPOSITORIES (keyed by database type)
            // Inject a specific one with [FromKeyedServices("PostgreSql")] attribute,
            // or use the unkeyed default which resolves to PostgreSQL.
            // =========================================================================

            // PostgreSQL repository (always available)
            services.AddKeyedScoped<IUserRepository>("PostgreSql", (serviceProvider, key) =>
            {
                var factory = serviceProvider.GetRequiredKeyedService<IConnectionFactory>("PostgreSqlFactory");
                return new PostgresUserRepository(factory);
            });

            // SQL Server repository (only registered when SQL Server is configured)
            if (!string.IsNullOrWhiteSpace(sqlServerConnectionString)
                && !sqlServerConnectionString.StartsWith("Your_"))
            {
                services.AddKeyedScoped<IUserRepository>("SqlServer", (serviceProvider, key) =>
                {
                    var factory = serviceProvider.GetRequiredKeyedService<IConnectionFactory>("SqlServerFactory");
                    return new UserRepository(factory);
                });
            }

            // Firebase repository (only registered when Firebase is configured)
            if (!string.IsNullOrWhiteSpace(firebaseProjectId)
                && !firebaseProjectId.StartsWith("your-"))
            {
                services.AddKeyedScoped<IUserRepository>("Firebase", (serviceProvider, key) =>
                {
                    var client = serviceProvider.GetRequiredKeyedService<IFirebaseClient>("FirebaseClient");
                    return new FirebaseUserRepository(client);
                });
            }

            // =========================================================================
            // 4. APPLICATION SERVICES
            // Default IUserRepository resolves to PostgreSQL.
            // Change this line when you want a different default backend.
            // =========================================================================
            services.TryAddScoped<IUserRepository>(serviceProvider =>
                serviceProvider.GetRequiredKeyedService<IUserRepository>("PostgreSql"));

            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IAuditLogService, AuditLogService>();
            services.AddScoped<IInviteService, InviteService>();
            services.AddScoped<IPasswordResetService, PasswordResetService>();

            // =========================================================================
            // 5. FILE STORAGE (MinIO)
            // =========================================================================
            services.Configure<FileStorageSettings>(configuration.GetSection("FileStorage"));

            var minioEndpoint  = configuration["MinIO__Endpoint"] ?? configuration["MinIO:Endpoint"] ?? "minio:9000";
            var minioAccessKey = configuration["MinIO__AccessKey"] ?? configuration["MinIO:AccessKey"] ?? "minioadmin";
            var minioSecretKey = configuration["MinIO__SecretKey"] ?? configuration["MinIO:SecretKey"] ?? "minioadmin123";

            services.AddSingleton<IMinioClient>(_ =>
                new MinioClient()
                    .WithEndpoint(minioEndpoint)
                    .WithCredentials(minioAccessKey, minioSecretKey)
                    .Build());

            services.AddScoped<IFileStorageService, MinioFileStorageService>();

            // =========================================================================
            // 6. EMAIL SERVICE
            // =========================================================================
            services.Configure<EmailSettings>(configuration.GetSection("Email"));
            services.AddScoped<IEmailService, MailKitEmailService>();

            // =========================================================================
            // 7. MFA SERVICE
            // =========================================================================
            services.AddScoped<IMfaService, MfaService>();

            return services;
        }
    }
}

