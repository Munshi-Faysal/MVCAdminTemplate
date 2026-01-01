using System.ComponentModel.DataAnnotations;

namespace MVCAdminTemplate.Models.ViewModels;

public class RoleViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int UserCount { get; set; }
}

public class CreateRoleViewModel
{
    [Required]
    [Display(Name = "Role Name")]
    public string Name { get; set; } = string.Empty;
}

public class EditRoleViewModel
{
    public string Id { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Role Name")]
    public string Name { get; set; } = string.Empty;
}

