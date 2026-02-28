using EnterpriseApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EnterpriseApp.Infrastructure.Data;

/// <summary>
/// Runs once at application startup to apply pending migrations and fix
/// seed data that cannot be set at migration time (e.g. BCrypt hashes).
///
/// Logs a warning if the default admin password is still in use â€” this
/// should be changed immediately after first deployment.
/// </summary>
public static class DbInitializer
{
    // The placeholder hash written by SeedData in ApplicationDbContext.
    // DbInitializer detects this and replaces it with a real BCrypt hash.
    private const string PlaceholderHashPrefix = "$2a$11$xQdQ5Z";

    public static async Task InitialiseAsync(IServiceProvider services, ILogger logger)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Apply any pending EF Core migrations automatically on startup.
        // InMemory provider (used in tests) doesn't support migrations â€” use EnsureCreated instead.
        if (db.Database.IsRelational())
            await db.Database.MigrateAsync();
        else
            await db.Database.EnsureCreatedAsync();
        logger.LogInformation("Database migrations applied.");

        // Fix admin password if still the placeholder from seed data.
        var adminUser = await db.Users
            .FirstOrDefaultAsync(u => u.Email == "admin@ENTERPRISEAPP.local");

        if (adminUser is not null && adminUser.PasswordHash.StartsWith(PlaceholderHashPrefix))
        {
            adminUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123", 11);
            await db.SaveChangesAsync();

            logger.LogWarning(
                "âš ï¸  Default admin password set to 'Admin@123'. " +
                "CHANGE THIS IMMEDIATELY via the user management API before going to production.");
        }
    }
}
