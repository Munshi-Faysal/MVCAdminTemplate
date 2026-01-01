using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVCAdminTemplate.Models;

namespace MVCAdminTemplate.Data;

public static class SeedData
{
    public static async Task InitializeAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // Ensure database is created (migrations should be run first)
        await context.Database.EnsureCreatedAsync();

        // Create roles
        string[] roles = { "Admin", "UserManager", "User" };
        var createdRoles = new Dictionary<string, IdentityRole>();

        foreach (var roleName in roles)
        {
            IdentityRole? role = null;
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                role = new IdentityRole(roleName);
                var createResult = await roleManager.CreateAsync(role);
                if (createResult.Succeeded)
                {
                    createdRoles[roleName] = role;
                }
            }
            else
            {
                role = await roleManager.FindByNameAsync(roleName);
                if (role != null)
                {
                    createdRoles[roleName] = role;
                }
            }
        }

        // Create default admin user
        if (await userManager.FindByEmailAsync("admin@admin.com") == null)
        {
            var adminUser = new ApplicationUser
            {
                UserName = "admin@admin.com",
                Email = "admin@admin.com",
                FirstName = "Admin",
                LastName = "User",
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // Seed menus if they don't exist
        await SeedMenusAsync(context, createdRoles);
    }

    private static async Task SeedMenusAsync(ApplicationDbContext context, Dictionary<string, IdentityRole> roles)
    {
        // Check if menus already exist
        if (await context.Menus.AnyAsync())
        {
            return; // Menus already seeded
        }

        var adminRole = roles.ContainsKey("Admin") ? roles["Admin"] : null;
        var userManagerRole = roles.ContainsKey("UserManager") ? roles["UserManager"] : null;
        var userRole = roles.ContainsKey("User") ? roles["User"] : null;

        // Create Dashboard menu
        var dashboardMenu = new Menu
        {
            Name = "Dashboard",
            Controller = "Home",
            Action = "Dashboard",
            Icon = "bi bi-speedometer2",
            DisplayOrder = 1,
            IsActive = true
        };
        context.Menus.Add(dashboardMenu);
        await context.SaveChangesAsync();

        // Add Dashboard permissions - all authenticated users can view
        if (adminRole != null)
        {
            context.MenuPermissions.Add(new MenuPermission
            {
                MenuId = dashboardMenu.Id,
                RoleId = adminRole.Id,
                PermissionType = PermissionType.View
            });
        }
        if (userManagerRole != null)
        {
            context.MenuPermissions.Add(new MenuPermission
            {
                MenuId = dashboardMenu.Id,
                RoleId = userManagerRole.Id,
                PermissionType = PermissionType.View
            });
        }
        if (userRole != null)
        {
            context.MenuPermissions.Add(new MenuPermission
            {
                MenuId = dashboardMenu.Id,
                RoleId = userRole.Id,
                PermissionType = PermissionType.View
            });
        }

        // Create Users menu
        var usersMenu = new Menu
        {
            Name = "Users",
            Controller = "Users",
            Action = "Index",
            Icon = "bi bi-people",
            DisplayOrder = 2,
            IsActive = true
        };
        context.Menus.Add(usersMenu);
        await context.SaveChangesAsync();

        // Add Users permissions - Admin and UserManager can view
        if (adminRole != null)
        {
            context.MenuPermissions.Add(new MenuPermission
            {
                MenuId = usersMenu.Id,
                RoleId = adminRole.Id,
                PermissionType = PermissionType.FullAccess
            });
        }
        if (userManagerRole != null)
        {
            context.MenuPermissions.Add(new MenuPermission
            {
                MenuId = usersMenu.Id,
                RoleId = userManagerRole.Id,
                PermissionType = PermissionType.View | PermissionType.Create | PermissionType.Edit
            });
        }

        // Create Settings parent menu
        var settingsMenu = new Menu
        {
            Name = "Settings",
            Icon = "bi bi-gear",
            DisplayOrder = 3,
            IsActive = true
        };
        context.Menus.Add(settingsMenu);
        await context.SaveChangesAsync();

        // Add Settings view permission for Admin only
        if (adminRole != null)
        {
            context.MenuPermissions.Add(new MenuPermission
            {
                MenuId = settingsMenu.Id,
                RoleId = adminRole.Id,
                PermissionType = PermissionType.View
            });
        }

        // Create User Role submenu
        var userRoleMenu = new Menu
        {
            Name = "User Role",
            Controller = "Roles",
            Action = "Index",
            Icon = "bi bi-shield-lock",
            ParentMenuId = settingsMenu.Id,
            DisplayOrder = 1,
            IsActive = true
        };
        context.Menus.Add(userRoleMenu);
        await context.SaveChangesAsync();

        // Add User Role permissions - Admin only
        if (adminRole != null)
        {
            context.MenuPermissions.Add(new MenuPermission
            {
                MenuId = userRoleMenu.Id,
                RoleId = adminRole.Id,
                PermissionType = PermissionType.FullAccess
            });
        }

        // Create User Role Policy submenu
        var policyMenu = new Menu
        {
            Name = "User Role Policy",
            Controller = "Policies",
            Action = "Index",
            Icon = "bi bi-shield-check",
            ParentMenuId = settingsMenu.Id,
            DisplayOrder = 2,
            IsActive = true
        };
        context.Menus.Add(policyMenu);
        await context.SaveChangesAsync();

        // Add Policy permissions - Admin only
        if (adminRole != null)
        {
            context.MenuPermissions.Add(new MenuPermission
            {
                MenuId = policyMenu.Id,
                RoleId = adminRole.Id,
                PermissionType = PermissionType.FullAccess
            });
        }

        // Create Menu Management submenu
        var menuManagementMenu = new Menu
        {
            Name = "Menu Management",
            Controller = "MenuManagement",
            Action = "Index",
            Icon = "bi bi-list-ul",
            ParentMenuId = settingsMenu.Id,
            DisplayOrder = 3,
            IsActive = true
        };
        context.Menus.Add(menuManagementMenu);
        await context.SaveChangesAsync();

        // Add Menu Management permissions - Admin only
        if (adminRole != null)
        {
            context.MenuPermissions.Add(new MenuPermission
            {
                MenuId = menuManagementMenu.Id,
                RoleId = adminRole.Id,
                PermissionType = PermissionType.FullAccess
            });
        }

        await context.SaveChangesAsync();
    }
}

