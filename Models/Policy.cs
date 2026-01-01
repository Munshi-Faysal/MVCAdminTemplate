using System.ComponentModel.DataAnnotations;

namespace MVCAdminTemplate.Models;

public class Policy
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Description { get; set; }

    [Required]
    [StringLength(50)]
    public string PolicyKey { get; set; } = string.Empty; // Unique key for policy (e.g., "UserManagement", "RoleManagement")

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation property for many-to-many relationship with roles
    public virtual ICollection<PolicyRole> PolicyRoles { get; set; } = new List<PolicyRole>();
}

public class PolicyRole
{
    public int PolicyId { get; set; }
    public string RoleId { get; set; } = string.Empty;

    public virtual Policy? Policy { get; set; }
    public virtual Microsoft.AspNetCore.Identity.IdentityRole? Role { get; set; }
}

