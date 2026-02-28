namespace EnterpriseApp.Core.DTOs.Files;

public record FileUploadResponse(
    Guid Id,
    string OriginalFileName,
    string ContentType,
    long SizeBytes,
    DateTime UploadedAt
);

public record FileListItemDto(
    Guid Id,
    string OriginalFileName,
    string ContentType,
    long SizeBytes,
    DateTime UploadedAt,
    Guid UploadedBy
);

public record FileDownloadResponse(
    string DownloadUrl,
    string OriginalFileName,
    DateTime ExpiresAt
);

public record FileListResponse(
    IEnumerable<FileListItemDto> Items,
    int TotalCount,
    int Page,
    int PageSize
);
