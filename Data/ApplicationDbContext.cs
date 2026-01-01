using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVCAdminTemplate.Models;

namespace MVCAdminTemplate.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Policy> Policies { get; set; }
    public DbSet<PolicyRole> PolicyRoles { get; set; }
    public DbSet<Menu> Menus { get; set; }
    public DbSet<MenuPermission> MenuPermissions { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure Policy entity
        builder.Entity<Policy>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.PolicyKey).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.PolicyKey).IsRequired().HasMaxLength(50);
        });

        // Configure PolicyRole many-to-many relationship
        builder.Entity<PolicyRole>(entity =>
        {
            entity.HasKey(e => new { e.PolicyId, e.RoleId });
            entity.HasOne(e => e.Policy)
                .WithMany(p => p.PolicyRoles)
                .HasForeignKey(e => e.PolicyId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Role)
                .WithMany()
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Menu entity
        builder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.Controller).HasMaxLength(100);
            entity.Property(e => e.Action).HasMaxLength(100);
            entity.Property(e => e.Icon).HasMaxLength(200);
            entity.HasOne(e => e.ParentMenu)
                .WithMany(m => m.SubMenus)
                .HasForeignKey(e => e.ParentMenuId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure MenuPermission entity
        builder.Entity<MenuPermission>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Menu)
                .WithMany(m => m.MenuPermissions)
                .HasForeignKey(e => e.MenuId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Role)
                .WithMany()
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.MenuId, e.RoleId, e.PermissionType }).IsUnique();
        });
    }
}

