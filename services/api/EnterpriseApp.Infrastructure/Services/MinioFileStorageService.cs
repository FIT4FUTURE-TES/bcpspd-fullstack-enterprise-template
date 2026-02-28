using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;
using EnterpriseApp.Core.Service_Interfaces;
using EnterpriseApp.Core.Settings;

namespace EnterpriseApp.Infrastructure.Services;

public class MinioFileStorageService : IFileStorageService
{
    private readonly IMinioClient _minio;
    private readonly FileStorageSettings _settings;
    private readonly ILogger<MinioFileStorageService> _logger;

    public MinioFileStorageService(
        IMinioClient minio,
        IOptions<FileStorageSettings> settings,
        ILogger<MinioFileStorageService> logger)
    {
        _minio = minio;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task EnsureBucketExistsAsync(CancellationToken ct = default)
    {
        var exists = await _minio.BucketExistsAsync(
            new BucketExistsArgs().WithBucket(_settings.BucketName), ct);

        if (!exists)
        {
            await _minio.MakeBucketAsync(
                new MakeBucketArgs().WithBucket(_settings.BucketName), ct);
            _logger.LogInformation("Created MinIO bucket {Bucket}", _settings.BucketName);
        }
    }

    public async Task<string> UploadAsync(
        Stream stream,
        string fileName,
        string contentType,
        long sizeBytes,
        CancellationToken ct = default)
    {
        var category = GetCategory(contentType);
        var extension = Path.GetExtension(fileName);
        var storageKey = $"{category}/{Guid.NewGuid()}{extension}";

        var args = new PutObjectArgs()
            .WithBucket(_settings.BucketName)
            .WithObject(storageKey)
            .WithStreamData(stream)
            .WithObjectSize(sizeBytes)
            .WithContentType(contentType);

        await _minio.PutObjectAsync(args, ct);
        _logger.LogInformation("Uploaded file {OriginalName} â†’ {StorageKey}", fileName, storageKey);
        return storageKey;
    }

    public async Task<string> GetPresignedDownloadUrlAsync(
        string storageKey,
        int expiryMinutes = 15,
        CancellationToken ct = default)
    {
        var args = new PresignedGetObjectArgs()
            .WithBucket(_settings.BucketName)
            .WithObject(storageKey)
            .WithExpiry(expiryMinutes * 60);

        return await _minio.PresignedGetObjectAsync(args);
    }

    public async Task DeleteAsync(string storageKey, CancellationToken ct = default)
    {
        var args = new RemoveObjectArgs()
            .WithBucket(_settings.BucketName)
            .WithObject(storageKey);

        await _minio.RemoveObjectAsync(args, ct);
        _logger.LogInformation("Deleted file {StorageKey}", storageKey);
    }

    private static string GetCategory(string contentType) => contentType switch
    {
        var ct when ct.StartsWith("image/") => "images",
        var ct when ct.StartsWith("video/") => "videos",
        "application/pdf"
        or "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
        or "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        or "text/csv" => "documents",
        _ => "other"
    };
}
