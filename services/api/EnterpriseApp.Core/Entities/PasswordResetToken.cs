using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnterpriseApp.Core.Entities;

/// <summary>
/// A one-time password reset token. Only the SHA256 hash is stored â€” never the raw token.
/// Expires after 1 hour. Consumed on successful password reset.
/// </summary>
[Table("PasswordResetTokens")]
public class PasswordResetToken
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    [Required]
    [MaxLength(64)]
    public string TokenHash { get; set; } = string.Empty; // SHA256 hex of the raw token

    public DateTime ExpiresAt { get; set; }

    public DateTime? UsedAt { get; set; } // Null = unused, set = consumed

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(UserId))]
    public virtual User? User { get; set; }
}
