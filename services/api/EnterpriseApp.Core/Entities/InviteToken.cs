using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnterpriseApp.Core.Entities;

/// <summary>
/// A one-time invite token issued by an admin to allow a specific email address
/// to self-register. The raw token is never stored â€” only a SHA256 hash.
/// </summary>
[Table("InviteTokens")]
public class InviteToken
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(64)]
    public string TokenHash { get; set; } = string.Empty; // SHA256 hex of the raw token

    [Required]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty; // Must match on registration

    [Required]
    [MaxLength(50)]
    public string Role { get; set; } = "User"; // Role assigned on successful registration

    public DateTime ExpiresAt { get; set; }   // Token is invalid after this time

    public DateTime? UsedAt { get; set; }     // Null = unused, set = consumed

    public Guid CreatedById { get; set; }     // Admin who issued the invite

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
