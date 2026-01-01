using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCAdminTemplate.Data;
using MVCAdminTemplate.Models;
using MVCAdminTemplate.Models.ViewModels;

namespace MVCAdminTemplate.Controllers;

[Authorize(Policy = "RoleManagement")]
public class PoliciesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ILogger<PoliciesController> _logger;

    public PoliciesController(
        ApplicationDbContext context,
        RoleManager<IdentityRole> roleManager,
        ILogger<PoliciesController> logger)
    {
        _context = context;
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var policies = await _context.Policies
            .Include(p => p.PolicyRoles)
                .ThenInclude(pr => pr.Role)
            .OrderBy(p => p.Name)
            .ToListAsync();

        var viewModels = policies.Select(p => new PolicyViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            PolicyKey = p.PolicyKey,
            IsActive = p.IsActive,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            AssignedRoles = p.PolicyRoles.Select(pr => pr.Role?.Name ?? string.Empty).Where(r => !string.IsNullOrEmpty(r)).ToList()
        }).ToList();

        return View(viewModels);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
        var model = new CreatePolicyViewModel
        {
            AvailableRoles = roles.Select(r => new RoleOption
            {
                Id = r.Id,
                Name = r.Name ?? string.Empty,
                IsSelected = false
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePolicyViewModel model)
    {
        if (ModelState.IsValid)
        {
            // Check if PolicyKey already exists
            if (await _context.Policies.AnyAsync(p => p.PolicyKey == model.PolicyKey))
            {
                ModelState.AddModelError(nameof(model.PolicyKey), "Policy Key already exists. Please choose a different key.");
                model.AvailableRoles = await GetRoleOptions(model.SelectedRoleIds);
                return View(model);
            }

            var policy = new Policy
            {
                Name = model.Name,
                Description = model.Description,
                PolicyKey = model.PolicyKey,
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _context.Policies.Add(policy);
            await _context.SaveChangesAsync();

            // Assign roles to policy
            if (model.SelectedRoleIds.Any())
            {
                foreach (var roleId in model.SelectedRoleIds)
                {
                    var policyRole = new PolicyRole
                    {
                        PolicyId = policy.Id,
                        RoleId = roleId
                    };
                    _context.PolicyRoles.Add(policyRole);
                }
                await _context.SaveChangesAsync();
            }

            _logger.LogInformation("Policy created: {PolicyKey}", model.PolicyKey);
            return RedirectToAction(nameof(Index));
        }

        model.AvailableRoles = await GetRoleOptions(model.SelectedRoleIds);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var policy = await _context.Policies
            .Include(p => p.PolicyRoles)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (policy == null)
        {
            return NotFound();
        }

        var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
        var selectedRoleIds = policy.PolicyRoles.Select(pr => pr.RoleId).ToList();

        var model = new EditPolicyViewModel
        {
            Id = policy.Id,
            Name = policy.Name,
            Description = policy.Description,
            PolicyKey = policy.PolicyKey,
            IsActive = policy.IsActive,
            SelectedRoleIds = selectedRoleIds,
            AvailableRoles = roles.Select(r => new RoleOption
            {
                Id = r.Id,
                Name = r.Name ?? string.Empty,
                IsSelected = selectedRoleIds.Contains(r.Id)
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditPolicyViewModel model)
    {
        if (ModelState.IsValid)
        {
            var policy = await _context.Policies
                .Include(p => p.PolicyRoles)
                .FirstOrDefaultAsync(p => p.Id == model.Id);

            if (policy == null)
            {
                return NotFound();
            }

            // Check if PolicyKey already exists (excluding current policy)
            if (await _context.Policies.AnyAsync(p => p.PolicyKey == model.PolicyKey && p.Id != model.Id))
            {
                ModelState.AddModelError(nameof(model.PolicyKey), "Policy Key already exists. Please choose a different key.");
                model.AvailableRoles = await GetRoleOptions(model.SelectedRoleIds);
                return View(model);
            }

            policy.Name = model.Name;
            policy.Description = model.Description;
            policy.PolicyKey = model.PolicyKey;
            policy.IsActive = model.IsActive;
            policy.UpdatedAt = DateTime.UtcNow;

            // Update role assignments
            var existingRoleIds = policy.PolicyRoles.Select(pr => pr.RoleId).ToList();
            var rolesToAdd = model.SelectedRoleIds.Except(existingRoleIds).ToList();
            var rolesToRemove = existingRoleIds.Except(model.SelectedRoleIds).ToList();

            foreach (var roleId in rolesToAdd)
            {
                _context.PolicyRoles.Add(new PolicyRole
                {
                    PolicyId = policy.Id,
                    RoleId = roleId
                });
            }

            foreach (var roleId in rolesToRemove)
            {
                var policyRole = policy.PolicyRoles.First(pr => pr.RoleId == roleId);
                _context.PolicyRoles.Remove(policyRole);
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Policy updated: {PolicyKey}", model.PolicyKey);
            return RedirectToAction(nameof(Index));
        }

        model.AvailableRoles = await GetRoleOptions(model.SelectedRoleIds);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var policy = await _context.Policies
            .Include(p => p.PolicyRoles)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (policy == null)
        {
            return NotFound();
        }

        // Remove all role assignments
        _context.PolicyRoles.RemoveRange(policy.PolicyRoles);
        _context.Policies.Remove(policy);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Policy deleted: {PolicyKey}", policy.PolicyKey);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var policy = await _context.Policies.FindAsync(id);
        if (policy == null)
        {
            return NotFound();
        }

        policy.IsActive = !policy.IsActive;
        policy.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task<List<RoleOption>> GetRoleOptions(List<string> selectedRoleIds)
    {
        var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
        return roles.Select(r => new RoleOption
        {
            Id = r.Id,
            Name = r.Name ?? string.Empty,
            IsSelected = selectedRoleIds.Contains(r.Id)
        }).ToList();
    }
}

