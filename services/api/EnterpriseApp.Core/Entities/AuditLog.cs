using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnterpriseApp.Core.Entities;

/// <summary>
/// Audit log for tracking security-critical actions
/// Immutable record of who did what and when
/// </summary>
[Table("AuditLogs")]
public class AuditLog
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid? UserId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Action { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Resource { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? ResourceId { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? IpAddress { get; set; }

    [MaxLength(500)]
    public string? UserAgent { get; set; }

    /// <summary>
    /// JSON string containing additional details about the action
    /// </summary>
    [Column(TypeName = "jsonb")]
    public string? Details { get; set; }

    [MaxLength(50)]
    public string? Severity { get; set; } // Info, Warning, Error, Critical

    public bool Success { get; set; } = true;

    [MaxLength(500)]
    public string? ErrorMessage { get; set; }

    // Navigation properties
    [ForeignKey(nameof(UserId))]
    public virtual User? User { get; set; }
}
