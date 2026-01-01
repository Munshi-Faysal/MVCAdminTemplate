using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MVCAdminTemplate.Data;

namespace MVCAdminTemplate.Services;

public class DynamicAuthorizationPolicyProvider : IAuthorizationPolicyProvider
{
    private readonly DefaultAuthorizationPolicyProvider _fallbackPolicyProvider;
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public DynamicAuthorizationPolicyProvider(
        IOptions<AuthorizationOptions> options,
        IServiceScopeFactory serviceScopeFactory)
    {
        _fallbackPolicyProvider = new DefaultAuthorizationPolicyProvider(options);
        _serviceScopeFactory = serviceScopeFactory;
    }

    public async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        // First try to get from database
        using var scope = _serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        var policy = await context.Policies
            .Include(p => p.PolicyRoles)
                .ThenInclude(pr => pr.Role)
            .FirstOrDefaultAsync(p => p.PolicyKey == policyName && p.IsActive);

        if (policy != null && policy.PolicyRoles.Any())
        {
            var roleNames = policy.PolicyRoles
                .Where(pr => pr.Role != null)
                .Select(pr => pr.Role!.Name!)
                .Where(name => !string.IsNullOrEmpty(name))
                .ToArray();

            if (roleNames.Any())
            {
                return new AuthorizationPolicyBuilder()
                    .RequireRole(roleNames)
                    .Build();
            }
        }

        // Fallback to default policy provider
        return await _fallbackPolicyProvider.GetPolicyAsync(policyName);
    }

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync()
    {
        return _fallbackPolicyProvider.GetDefaultPolicyAsync();
    }

    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync()
    {
        return _fallbackPolicyProvider.GetFallbackPolicyAsync();
    }
}

