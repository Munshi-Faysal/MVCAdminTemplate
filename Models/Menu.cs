using System.ComponentModel.DataAnnotations;

namespace MVCAdminTemplate.Models;

public class Menu
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Description { get; set; }

    [StringLength(100)]
    public string? Controller { get; set; }

    [StringLength(100)]
    public string? Action { get; set; }

    [StringLength(200)]
    public string? Icon { get; set; }

    public int? ParentMenuId { get; set; }
    public int DisplayOrder { get; set; } = 0;
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual Menu? ParentMenu { get; set; }
    public virtual ICollection<Menu> SubMenus { get; set; } = new List<Menu>();
    public virtual ICollection<MenuPermission> MenuPermissions { get; set; } = new List<MenuPermission>();
}

public enum PermissionType
{
    View = 1,
    Create = 2,
    Edit = 4,
    Delete = 8,
    FullAccess = 15 // View + Create + Edit + Delete
}

public class MenuPermission
{
    public int Id { get; set; }
    public int MenuId { get; set; }
    public string RoleId { get; set; } = string.Empty;
    public PermissionType PermissionType { get; set; }

    public virtual Menu? Menu { get; set; }
    public virtual Microsoft.AspNetCore.Identity.IdentityRole? Role { get; set; }
}

