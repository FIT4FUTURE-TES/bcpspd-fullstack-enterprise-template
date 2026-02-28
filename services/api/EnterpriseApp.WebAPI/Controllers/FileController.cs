using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using EnterpriseApp.Core.DTOs.Files;
using EnterpriseApp.Core.Entities;
using EnterpriseApp.Core.Service_Interfaces;
using EnterpriseApp.Core.Settings;
using EnterpriseApp.Infrastructure.Data;

namespace EnterpriseApp.WebAPI.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/files")]
[Authorize]
public class FileController : ControllerBase
{
    private readonly IFileStorageService _storage;
    private readonly ApplicationDbContext _db;
    private readonly FileStorageSettings _settings;
    private readonly ILogger<FileController> _logger;

    public FileController(
        IFileStorageService storage,
        ApplicationDbContext db,
        IOptions<FileStorageSettings> settings,
        ILogger<FileController> logger)
    {
        _storage  = storage;
        _db       = db;
        _settings = settings.Value;
        _logger   = logger;
    }

    /// <summary>Upload a file. Returns metadata including the file ID.</summary>
    [HttpPost("upload")]
    [RequestSizeLimit(524_288_000)] // 500 MB hard cap at HTTP layer
    public async Task<IActionResult> Upload(IFormFile file, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { error = "No file provided." });

        if (file.Length > _settings.MaxFileSizeBytes)
            return BadRequest(new { error = $"File exceeds maximum size of {_settings.MaxFileSizeBytes / 1_048_576} MB." });

        if (_settings.AllowedMimeTypes.Count > 0 && !_settings.AllowedMimeTypes.Contains(file.ContentType))
            return BadRequest(new { error = $"File type '{file.ContentType}' is not permitted." });

        var userId = GetUserId();
        if (userId == Guid.Empty)
            return Unauthorized();

        string storageKey;
        await using (var stream = file.OpenReadStream())
        {
            storageKey = await _storage.UploadAsync(stream, file.FileName, file.ContentType, file.Length, ct);
        }

        var meta = new FileMetadata
        {
            Id               = Guid.NewGuid(),
            OriginalFileName = file.FileName,
            StorageKey       = storageKey,
            BucketName       = _settings.BucketName,
            ContentType      = file.ContentType,
            SizeBytes        = file.Length,
            UploadedBy       = userId,
            UploadedAt       = DateTime.UtcNow
        };

        _db.FileMetadata.Add(meta);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("User {UserId} uploaded file {FileId} ({Name})", userId, meta.Id, file.FileName);

        return CreatedAtAction(nameof(Download), new { id = meta.Id },
            new FileUploadResponse(meta.Id, meta.OriginalFileName, meta.ContentType, meta.SizeBytes, meta.UploadedAt));
    }

    /// <summary>List files. Users see their own; Admins and above see all.</summary>
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        page     = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var userId   = GetUserId();
        var isAdmin  = User.IsInRole("Admin") || User.IsInRole("SysAdmin");

        var query = _db.FileMetadata
            .Where(f => !f.IsDeleted)
            .AsQueryable();

        if (!isAdmin)
            query = query.Where(f => f.UploadedBy == userId);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(f => f.UploadedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(f => new FileListItemDto(f.Id, f.OriginalFileName, f.ContentType, f.SizeBytes, f.UploadedAt, f.UploadedBy))
            .ToListAsync(ct);

        return Ok(new FileListResponse(items, total, page, pageSize));
    }

    /// <summary>Get a time-limited presigned download URL for a file.</summary>
    [HttpGet("{id:guid}/download")]
    public async Task<IActionResult> Download(Guid id, CancellationToken ct)
    {
        var meta = await _db.FileMetadata.FindAsync([id], ct);
        if (meta is null || meta.IsDeleted)
            return NotFound();

        var userId  = GetUserId();
        var isAdmin = User.IsInRole("Admin") || User.IsInRole("SysAdmin");

        if (!isAdmin && meta.UploadedBy != userId)
            return Forbid();

        var url     = await _storage.GetPresignedDownloadUrlAsync(meta.StorageKey, _settings.PresignedUrlExpiryMinutes, ct);
        var expires = DateTime.UtcNow.AddMinutes(_settings.PresignedUrlExpiryMinutes);

        return Ok(new FileDownloadResponse(url, meta.OriginalFileName, expires));
    }

    /// <summary>Soft-delete a file. Admins can delete any file; Users can only delete their own.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var meta = await _db.FileMetadata.FindAsync([id], ct);
        if (meta is null || meta.IsDeleted)
            return NotFound();

        var userId  = GetUserId();
        var isAdmin = User.IsInRole("Admin") || User.IsInRole("SysAdmin");

        if (!isAdmin && meta.UploadedBy != userId)
            return Forbid();

        meta.IsDeleted  = true;
        meta.DeletedAt  = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        // Remove from object storage only when Admin requests hard delete via query param
        if (isAdmin && Request.Query.ContainsKey("hard"))
            await _storage.DeleteAsync(meta.StorageKey, ct);

        _logger.LogInformation("User {UserId} deleted file {FileId}", userId, id);
        return NoContent();
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)
                 ?? User.FindFirst("sub");
        return claim is not null && Guid.TryParse(claim.Value, out var id) ? id : Guid.Empty;
    }
}
