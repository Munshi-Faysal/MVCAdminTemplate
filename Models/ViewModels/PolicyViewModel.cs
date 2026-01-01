using System.ComponentModel.DataAnnotations;

namespace MVCAdminTemplate.Models.ViewModels;

public class PolicyViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string PolicyKey { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<string> AssignedRoles { get; set; } = new();
}

public class CreatePolicyViewModel
{
    [Required]
    [StringLength(100)]
    [Display(Name = "Policy Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Policy Key")]
    [RegularExpression(@"^[A-Za-z][A-Za-z0-9_]*$", ErrorMessage = "Policy Key must start with a letter and contain only letters, numbers, and underscores.")]
    public string PolicyKey { get; set; } = string.Empty;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Assign to Roles")]
    public List<string> SelectedRoleIds { get; set; } = new();

    public List<RoleOption> AvailableRoles { get; set; } = new();
}

public class EditPolicyViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Policy Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Policy Key")]
    [RegularExpression(@"^[A-Za-z][A-Za-z0-9_]*$", ErrorMessage = "Policy Key must start with a letter and contain only letters, numbers, and underscores.")]
    public string PolicyKey { get; set; } = string.Empty;

    [Display(Name = "Active")]
    public bool IsActive { get; set; }

    [Display(Name = "Assign to Roles")]
    public List<string> SelectedRoleIds { get; set; } = new();

    public List<RoleOption> AvailableRoles { get; set; } = new();
}

public class RoleOption
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
}

