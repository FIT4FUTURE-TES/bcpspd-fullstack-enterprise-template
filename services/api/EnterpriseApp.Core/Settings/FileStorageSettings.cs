namespace EnterpriseApp.Core.Settings;

public class FileStorageSettings
{
    public string BucketName { get; set; } = "ENTERPRISEAPP-files";
    public long MaxFileSizeBytes { get; set; } = 524288000; // 500 MB default
    public int PresignedUrlExpiryMinutes { get; set; } = 15;
    public List<string> AllowedMimeTypes { get; set; } = [];
}
