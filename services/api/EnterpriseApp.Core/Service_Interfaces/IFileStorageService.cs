namespace EnterpriseApp.Core.Service_Interfaces;

public interface IFileStorageService
{
    /// <summary>Uploads a stream to object storage and returns the storage key.</summary>
    Task<string> UploadAsync(Stream stream, string fileName, string contentType, long sizeBytes, CancellationToken ct = default);

    /// <summary>Generates a time-limited presigned download URL.</summary>
    Task<string> GetPresignedDownloadUrlAsync(string storageKey, int expiryMinutes = 15, CancellationToken ct = default);

    /// <summary>Permanently removes the object from storage.</summary>
    Task DeleteAsync(string storageKey, CancellationToken ct = default);

    /// <summary>Ensures the configured bucket exists (called at startup).</summary>
    Task EnsureBucketExistsAsync(CancellationToken ct = default);
}
