using System.ComponentModel.DataAnnotations;
using MVCAdminTemplate.Models;

namespace MVCAdminTemplate.Models.ViewModels;

public class MenuViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Controller { get; set; }
    public string? Action { get; set; }
    public string? Icon { get; set; }
    public int? ParentMenuId { get; set; }
    public string? ParentMenuName { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public List<MenuPermissionViewModel> Permissions { get; set; } = new();
}

public class MenuPermissionViewModel
{
    public int Id { get; set; }
    public string RoleId { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public PermissionType PermissionType { get; set; }
    public bool CanView { get; set; }
    public bool CanCreate { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
}

public class CreateMenuViewModel
{
    [Required]
    [StringLength(100)]
    [Display(Name = "Menu Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [StringLength(100)]
    [Display(Name = "Controller")]
    public string? Controller { get; set; }

    [StringLength(100)]
    [Display(Name = "Action")]
    public string? Action { get; set; }

    [StringLength(200)]
    [Display(Name = "Icon (Bootstrap Icons class)")]
    public string? Icon { get; set; }

    [Display(Name = "Parent Menu")]
    public int? ParentMenuId { get; set; }

    [Display(Name = "Display Order")]
    public int DisplayOrder { get; set; } = 0;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public List<MenuOption> AvailableMenus { get; set; } = new();
}

public class EditMenuViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Menu Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [StringLength(100)]
    [Display(Name = "Controller")]
    public string? Controller { get; set; }

    [StringLength(100)]
    [Display(Name = "Action")]
    public string? Action { get; set; }

    [StringLength(200)]
    [Display(Name = "Icon (Bootstrap Icons class)")]
    public string? Icon { get; set; }

    [Display(Name = "Parent Menu")]
    public int? ParentMenuId { get; set; }

    [Display(Name = "Display Order")]
    public int DisplayOrder { get; set; } = 0;

    [Display(Name = "Active")]
    public bool IsActive { get; set; }

    public List<MenuOption> AvailableMenus { get; set; } = new();
    public List<MenuPermissionEditViewModel> Permissions { get; set; } = new();
}

public class MenuPermissionEditViewModel
{
    public int? Id { get; set; }
    public string RoleId { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public bool CanView { get; set; }
    public bool CanCreate { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
}

public class MenuOption
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

