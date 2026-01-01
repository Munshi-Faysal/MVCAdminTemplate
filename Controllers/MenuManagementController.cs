using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCAdminTemplate.Data;
using MVCAdminTemplate.Models;
using MVCAdminTemplate.Models.ViewModels;

namespace MVCAdminTemplate.Controllers;

[Authorize(Policy = "RoleManagement")]
public class MenuManagementController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ILogger<MenuManagementController> _logger;

    public MenuManagementController(
        ApplicationDbContext context,
        RoleManager<IdentityRole> roleManager,
        ILogger<MenuManagementController> logger)
    {
        _context = context;
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var menus = await _context.Menus
            .Include(m => m.ParentMenu)
            .Include(m => m.MenuPermissions)
                .ThenInclude(mp => mp.Role)
            .OrderBy(m => m.DisplayOrder)
            .ThenBy(m => m.Name)
            .ToListAsync();

        var viewModels = menus.Select(m => new MenuViewModel
        {
            Id = m.Id,
            Name = m.Name,
            Description = m.Description,
            Controller = m.Controller,
            Action = m.Action,
            Icon = m.Icon,
            ParentMenuId = m.ParentMenuId,
            ParentMenuName = m.ParentMenu?.Name,
            DisplayOrder = m.DisplayOrder,
            IsActive = m.IsActive,
            Permissions = m.MenuPermissions.Select(mp => new MenuPermissionViewModel
            {
                Id = mp.Id,
                RoleId = mp.RoleId,
                RoleName = mp.Role?.Name ?? string.Empty,
                PermissionType = mp.PermissionType,
                CanView = (mp.PermissionType & PermissionType.View) == PermissionType.View,
                CanCreate = (mp.PermissionType & PermissionType.Create) == PermissionType.Create,
                CanEdit = (mp.PermissionType & PermissionType.Edit) == PermissionType.Edit,
                CanDelete = (mp.PermissionType & PermissionType.Delete) == PermissionType.Delete
            }).ToList()
        }).ToList();

        return View(viewModels);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
        var menus = await _context.Menus.Where(m => m.IsActive).OrderBy(m => m.Name).ToListAsync();

        var model = new CreateMenuViewModel
        {
            AvailableMenus = menus.Select(m => new MenuOption
            {
                Id = m.Id,
                Name = m.Name
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMenuViewModel model)
    {
        if (ModelState.IsValid)
        {
            var menu = new Menu
            {
                Name = model.Name,
                Description = model.Description,
                Controller = model.Controller,
                Action = model.Action,
                Icon = model.Icon,
                ParentMenuId = model.ParentMenuId,
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive
            };

            _context.Menus.Add(menu);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Menu created: {Name}", model.Name);
            return RedirectToAction(nameof(Index));
        }

        var menus = await _context.Menus.Where(m => m.IsActive).OrderBy(m => m.Name).ToListAsync();
        model.AvailableMenus = menus.Select(m => new MenuOption
        {
            Id = m.Id,
            Name = m.Name
        }).ToList();

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var menu = await _context.Menus
            .Include(m => m.MenuPermissions)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (menu == null)
        {
            return NotFound();
        }

        var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
        var menus = await _context.Menus.Where(m => m.IsActive && m.Id != id).OrderBy(m => m.Name).ToListAsync();

        var model = new EditMenuViewModel
        {
            Id = menu.Id,
            Name = menu.Name,
            Description = menu.Description,
            Controller = menu.Controller,
            Action = menu.Action,
            Icon = menu.Icon,
            ParentMenuId = menu.ParentMenuId,
            DisplayOrder = menu.DisplayOrder,
            IsActive = menu.IsActive,
            AvailableMenus = menus.Select(m => new MenuOption
            {
                Id = m.Id,
                Name = m.Name
            }).ToList(),
            Permissions = roles.Select(r => new MenuPermissionEditViewModel
            {
                RoleId = r.Id,
                RoleName = r.Name ?? string.Empty,
                CanView = false,
                CanCreate = false,
                CanEdit = false,
                CanDelete = false
            }).ToList()
        };

        // Load existing permissions
        foreach (var permission in menu.MenuPermissions)
        {
            var permViewModel = model.Permissions.FirstOrDefault(p => p.RoleId == permission.RoleId);
            if (permViewModel != null)
            {
                permViewModel.Id = permission.Id;
                permViewModel.CanView = (permission.PermissionType & PermissionType.View) == PermissionType.View;
                permViewModel.CanCreate = (permission.PermissionType & PermissionType.Create) == PermissionType.Create;
                permViewModel.CanEdit = (permission.PermissionType & PermissionType.Edit) == PermissionType.Edit;
                permViewModel.CanDelete = (permission.PermissionType & PermissionType.Delete) == PermissionType.Delete;
            }
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditMenuViewModel model)
    {
        if (ModelState.IsValid)
        {
            var menu = await _context.Menus
                .Include(m => m.MenuPermissions)
                .FirstOrDefaultAsync(m => m.Id == model.Id);

            if (menu == null)
            {
                return NotFound();
            }

            menu.Name = model.Name;
            menu.Description = model.Description;
            menu.Controller = model.Controller;
            menu.Action = model.Action;
            menu.Icon = model.Icon;
            menu.ParentMenuId = model.ParentMenuId;
            menu.DisplayOrder = model.DisplayOrder;
            menu.IsActive = model.IsActive;

            // Update permissions
            var existingPermissions = menu.MenuPermissions.ToList();
            _context.MenuPermissions.RemoveRange(existingPermissions);

            foreach (var perm in model.Permissions)
            {
                if (perm.CanView || perm.CanCreate || perm.CanEdit || perm.CanDelete)
                {
                    var permissionType = PermissionType.View;
                    if (perm.CanCreate) permissionType |= PermissionType.Create;
                    if (perm.CanEdit) permissionType |= PermissionType.Edit;
                    if (perm.CanDelete) permissionType |= PermissionType.Delete;

                    var menuPermission = new MenuPermission
                    {
                        MenuId = menu.Id,
                        RoleId = perm.RoleId,
                        PermissionType = permissionType
                    };

                    _context.MenuPermissions.Add(menuPermission);
                }
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Menu updated: {Name}", model.Name);
            return RedirectToAction(nameof(Index));
        }

        var menus = await _context.Menus.Where(m => m.IsActive && m.Id != model.Id).OrderBy(m => m.Name).ToListAsync();
        model.AvailableMenus = menus.Select(m => new MenuOption
        {
            Id = m.Id,
            Name = m.Name
        }).ToList();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var menu = await _context.Menus
            .Include(m => m.MenuPermissions)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (menu == null)
        {
            return NotFound();
        }

        _context.MenuPermissions.RemoveRange(menu.MenuPermissions);
        _context.Menus.Remove(menu);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Menu deleted: {Name}", menu.Name);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var menu = await _context.Menus.FindAsync(id);
        if (menu == null)
        {
            return NotFound();
        }

        menu.IsActive = !menu.IsActive;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}

