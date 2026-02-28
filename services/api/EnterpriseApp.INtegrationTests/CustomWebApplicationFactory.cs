using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using EnterpriseApp.Core.Service_Interfaces;
using EnterpriseApp.Infrastructure.Data;

namespace EnterpriseApp.IntegrationTests;

/// <summary>
/// Custom WebApplicationFactory that replaces infrastructure dependencies
/// with test doubles so integration tests run without Docker.
///
/// Replacements:
///   EF Core             â†’ InMemory database (unique per factory instance)
///   IFileStorageService â†’ FakeFileStorageService (no MinIO SDK calls)
///
/// The real IMinioClient stays registered but is never resolved because
/// FakeFileStorageService bypasses it entirely â€” no network connection is made.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    public string DbName { get; } = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Replace EF Core with InMemory so tests run without a real database.
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<ApplicationDbContext>();
            services.AddDbContext<ApplicationDbContext>(opts =>
                opts.UseInMemoryDatabase(DbName));

            // Replace file storage with a no-op fake â€” prevents MinIO network calls.
            services.RemoveAll<IFileStorageService>();
            services.AddScoped<IFileStorageService, FakeFileStorageService>();
        });
    }
}

/// <summary>In-memory file storage â€” no external dependencies required.</summary>
public class FakeFileStorageService : IFileStorageService
{
    public Task<string> UploadAsync(Stream stream, string fileName, string contentType, long sizeBytes, CancellationToken ct = default)
        => Task.FromResult($"fake/{Guid.NewGuid()}{Path.GetExtension(fileName)}");

    public Task<string> GetPresignedDownloadUrlAsync(string storageKey, int expiryMinutes = 15, CancellationToken ct = default)
        => Task.FromResult($"https://fake-storage/download/{storageKey}?token=test");

    public Task DeleteAsync(string storageKey, CancellationToken ct = default)
        => Task.CompletedTask;

    public Task EnsureBucketExistsAsync(CancellationToken ct = default)
        => Task.CompletedTask;
}
