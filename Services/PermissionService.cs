using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVCAdminTemplate.Data;
using MVCAdminTemplate.Models;

namespace MVCAdminTemplate.Services;

public class PermissionService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public PermissionService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _userManager = userManager;
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// Check if current user has permission based on policy key from database
    /// </summary>
    public async Task<bool> HasPermissionAsync(string policyKey)
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user == null || user.Identity?.IsAuthenticated != true)
        {
            return false;
        }

        // Get policy from database
        var policy = await _context.Policies
            .Include(p => p.PolicyRoles)
                .ThenInclude(pr => pr.Role)
            .FirstOrDefaultAsync(p => p.PolicyKey == policyKey && p.IsActive);

        if (policy == null || !policy.PolicyRoles.Any())
        {
            return false;
        }

        // Get user's roles
        var userId = _userManager.GetUserId(user);
        if (string.IsNullOrEmpty(userId))
        {
            return false;
        }

        var userRoles = await _userManager.GetRolesAsync(await _userManager.FindByIdAsync(userId) ?? throw new InvalidOperationException("User not found"));

        // Check if user has any of the required roles
        var requiredRoleNames = policy.PolicyRoles
            .Where(pr => pr.Role != null)
            .Select(pr => pr.Role!.Name!)
            .Where(name => !string.IsNullOrEmpty(name))
            .ToList();

        return userRoles.Any(role => requiredRoleNames.Contains(role));
    }

    /// <summary>
    /// Check if current user can edit roles based on RoleManagement policy
    /// </summary>
    public async Task<bool> CanEditRolesAsync()
    {
        return await HasPermissionAsync("RoleManagement");
    }

    /// <summary>
    /// Check if current user can manage users based on UserManagement policy
    /// </summary>
    public async Task<bool> CanManageUsersAsync()
    {
        return await HasPermissionAsync("UserManagement");
    }

    /// <summary>
    /// Check if current user can manage policies based on RoleManagement policy
    /// </summary>
    public async Task<bool> CanManagePoliciesAsync()
    {
        return await HasPermissionAsync("RoleManagement");
    }

    /// <summary>
    /// Check if current user has permission to view a menu
    /// </summary>
    public async Task<bool> CanViewMenuAsync(string controller, string? action = null)
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user == null || user.Identity?.IsAuthenticated != true)
        {
            return false;
        }

        var userId = _userManager.GetUserId(user);
        if (string.IsNullOrEmpty(userId))
        {
            return false;
        }

        var appUser = await _userManager.FindByIdAsync(userId);
        if (appUser == null)
        {
            return false;
        }

        var userRoles = await _userManager.GetRolesAsync(appUser);

        var menu = await _context.Menus
            .Include(m => m.MenuPermissions)
                .ThenInclude(mp => mp.Role)
            .FirstOrDefaultAsync(m => m.Controller == controller && 
                (action == null || m.Action == action) && 
                m.IsActive);

        if (menu == null)
        {
            return false; // Menu not found or not active
        }

        // Check if user has View permission
        var hasPermission = menu.MenuPermissions
            .Where(mp => mp.Role != null && userRoles.Contains(mp.Role.Name!))
            .Any(mp => (mp.PermissionType & Models.PermissionType.View) == Models.PermissionType.View);

        return hasPermission;
    }

    /// <summary>
    /// Check if current user has specific permission type for a menu
    /// </summary>
    public async Task<bool> HasMenuPermissionAsync(string controller, string? action, Models.PermissionType permissionType)
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user == null || user.Identity?.IsAuthenticated != true)
        {
            return false;
        }

        var userId = _userManager.GetUserId(user);
        if (string.IsNullOrEmpty(userId))
        {
            return false;
        }

        var appUser = await _userManager.FindByIdAsync(userId);
        if (appUser == null)
        {
            return false;
        }

        var userRoles = await _userManager.GetRolesAsync(appUser);

        var menu = await _context.Menus
            .Include(m => m.MenuPermissions)
                .ThenInclude(mp => mp.Role)
            .FirstOrDefaultAsync(m => m.Controller == controller && 
                (action == null || m.Action == action) && 
                m.IsActive);

        if (menu == null)
        {
            return false;
        }

        var hasPermission = menu.MenuPermissions
            .Where(mp => mp.Role != null && userRoles.Contains(mp.Role.Name!))
            .Any(mp => (mp.PermissionType & permissionType) == permissionType);

        return hasPermission;
    }

    /// <summary>
    /// Get all menus that the current user can view
    /// </summary>
    public async Task<List<Models.Menu>> GetAccessibleMenusAsync()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user == null || user.Identity?.IsAuthenticated != true)
        {
            return new List<Models.Menu>();
        }

        var userId = _userManager.GetUserId(user);
        if (string.IsNullOrEmpty(userId))
        {
            return new List<Models.Menu>();
        }

        var appUser = await _userManager.FindByIdAsync(userId);
        if (appUser == null)
        {
            return new List<Models.Menu>();
        }

        var userRoles = await _userManager.GetRolesAsync(appUser);

        var menus = await _context.Menus
            .Include(m => m.MenuPermissions)
                .ThenInclude(mp => mp.Role)
            .Where(m => m.IsActive && m.ParentMenuId == null)
            .OrderBy(m => m.DisplayOrder)
            .ThenBy(m => m.Name)
            .ToListAsync();

        // Load submenus for each menu
        foreach (var menu in menus)
        {
            var subMenus = await _context.Menus
                .Include(m => m.MenuPermissions)
                    .ThenInclude(mp => mp.Role)
                .Where(m => m.ParentMenuId == menu.Id && m.IsActive)
                .OrderBy(m => m.DisplayOrder)
                .ThenBy(m => m.Name)
                .ToListAsync();
            
            menu.SubMenus = subMenus;
        }

        var accessibleMenus = menus.Where(m =>
        {
            // Check if user has View permission for this menu
            var hasPermission = m.MenuPermissions
                .Where(mp => mp.Role != null && userRoles.Contains(mp.Role.Name!))
                .Any(mp => (mp.PermissionType & Models.PermissionType.View) == Models.PermissionType.View);

            return hasPermission;
        }).ToList();

        return accessibleMenus;
    }
}

