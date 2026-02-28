using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnterpriseApp.Core.Entities;

/// <summary>
/// A user-created email template managed via the admin panel.
/// Templates use Handlebars syntax: {{firstName}}, {{resetLink}}, etc.
///
/// Hardcoded system emails (password reset, welcome) are NOT stored here â€”
/// they are embedded in the email service. Only user-defined custom templates live here.
///
/// Example slugs: "monthly-report", "project-update", "client-notification"
/// </summary>
[Table("EmailTemplates")]
public class EmailTemplate
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// URL-safe unique identifier used in code: SendFromUserTemplateAsync("monthly-report", vars).
    /// Lowercase, hyphens only (e.g. "monthly-report", "client-update").
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Slug { get; set; } = string.Empty;

    /// <summary>Human-readable name shown in the admin panel.</summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Optional description of when/why this template is used.</summary>
    [MaxLength(500)]
    public string? Description { get; set; }

    /// <summary>Email subject line â€” supports Handlebars: "Update for {{projectName}}"</summary>
    [Required]
    [MaxLength(500)]
    public string SubjectTemplate { get; set; } = string.Empty;

    /// <summary>Full HTML email body â€” supports Handlebars variables.</summary>
    [Required]
    public string HtmlBodyTemplate { get; set; } = string.Empty;

    /// <summary>
    /// Optional plain-text fallback for email clients that don't render HTML.
    /// If null, the service strips HTML tags automatically.
    /// </summary>
    public string? PlainTextTemplate { get; set; }

    /// <summary>Inactive templates cannot be sent â€” they remain in DB for history.</summary>
    public bool IsActive { get; set; } = true;

    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
}
