using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnterpriseApp.Core.Entities;

/// <summary>
/// Represents a permission in the system (Create, Read, Update, Delete, Execute)
/// Permissions are granular actions on specific resources
/// </summary>
[Table("Permissions")]
public class Permission
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Description { get; set; }

    /// <summary>
    /// The resource this permission applies to (Users, Documents, Reports, etc.)
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Resource { get; set; } = string.Empty;

    /// <summary>
    /// The action allowed (Create, Read, Update, Delete, Execute, Export, etc.)
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Action { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
