using Microsoft.EntityFrameworkCore;
using EnterpriseApp.Core.Entities;

namespace EnterpriseApp.Infrastructure.Data;

/// <summary>
/// Main database context for the application
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        
        // Suppress the PendingModelChangesWarning for seed data
        optionsBuilder.ConfigureWarnings(warnings =>
            warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
    }

    // DbSets for all entities
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<InviteToken> InviteTokens => Set<InviteToken>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<FileMetadata> FileMetadata => Set<FileMetadata>();
    public DbSet<EmailTemplate> EmailTemplates => Set<EmailTemplate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).IsRequired();
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.FirstName).IsRequired();
            entity.Property(e => e.LastName).IsRequired();
        });

        // Configure Role entity
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.Property(e => e.Name).IsRequired();
        });

        // Configure UserRole entity (Many-to-Many)
        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.UserId, e.RoleId }).IsUnique();

            entity.HasOne(e => e.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Permission entity
        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.Resource, e.Action }).IsUnique();
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.Resource).IsRequired();
            entity.Property(e => e.Action).IsRequired();
        });

        // Configure RolePermission entity (Many-to-Many)
        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.RoleId, e.PermissionId }).IsUnique();

            entity.HasOne(e => e.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(e => e.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure RefreshToken entity
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Token);
            entity.HasIndex(e => e.UserId);

            entity.HasOne(e => e.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure AuditLog entity
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.Timestamp);
            entity.HasIndex(e => new { e.Resource, e.Action });

            entity.HasOne(e => e.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Configure InviteToken entity
        modelBuilder.Entity<InviteToken>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.TokenHash).IsUnique();
            entity.HasIndex(e => e.Email);
            entity.Property(e => e.TokenHash).IsRequired().HasMaxLength(64);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
            entity.Property(e => e.Role).IsRequired().HasMaxLength(50).HasDefaultValue("User");
        });

        // Configure PasswordResetToken entity
        modelBuilder.Entity<PasswordResetToken>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.TokenHash).IsUnique();
            entity.HasIndex(e => e.UserId);
            entity.Property(e => e.TokenHash).IsRequired().HasMaxLength(64);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure FileMetadata entity
        modelBuilder.Entity<FileMetadata>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.UploadedBy);
            entity.HasIndex(e => e.IsDeleted);
            entity.Property(e => e.OriginalFileName).IsRequired().HasMaxLength(512);
            entity.Property(e => e.StorageKey).IsRequired().HasMaxLength(1024);
            entity.Property(e => e.BucketName).IsRequired().HasMaxLength(128);
            entity.Property(e => e.ContentType).IsRequired().HasMaxLength(256);
        });

        // Seed initial data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        var seedTimestamp = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // â”€â”€ Roles â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        // Hierarchy: SysAdmin > Admin > Manager > User > ReadOnly
        var sysAdminRoleId = Guid.Parse("55555555-5555-5555-5555-555555555555");
        var adminRoleId    = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var managerRoleId  = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var userRoleId     = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var readOnlyRoleId = Guid.Parse("44444444-4444-4444-4444-444444444444");

        modelBuilder.Entity<Role>().HasData(
            new Role { Id = sysAdminRoleId, Name = "SysAdmin", Description = "Infrastructure config, system settings, environment variables, audit logs", IsSystemRole = true, IsActive = true, CreatedAt = seedTimestamp },
            new Role { Id = adminRoleId,    Name = "Admin",    Description = "Full business operations â€” user management, role assignment, all features", IsSystemRole = true, IsActive = true, CreatedAt = seedTimestamp },
            new Role { Id = managerRoleId,  Name = "Manager",  Description = "Team oversight, approvals, cross-user data access and reporting",           IsSystemRole = true, IsActive = true, CreatedAt = seedTimestamp },
            new Role { Id = userRoleId,     Name = "User",     Description = "Standard user â€” own records, assigned tasks, day-to-day workflows",         IsSystemRole = true, IsActive = true, CreatedAt = seedTimestamp },
            new Role { Id = readOnlyRoleId, Name = "ReadOnly", Description = "View-only access â€” auditors, legacy integrations, RAG chatbot",             IsSystemRole = true, IsActive = true, CreatedAt = seedTimestamp }
        );

        // â”€â”€ Permissions â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        // 7 resources Ã— 5 actions = 35 permissions.
        // SystemConfig is restricted to SysAdmin (infrastructure-level operations).
        // IDs are fully static: 00000000-0000-0000-0000-{index:D12}
        var permissionIndex = 1;
        var permissions     = new List<Permission>();
        var resources       = new[] { "Users", "Roles", "Permissions", "Documents", "Reports", "Settings", "SystemConfig" };
        var actions         = new[] { "Create", "Read", "Update", "Delete", "Execute" };

        foreach (var resource in resources)
            foreach (var action in actions)
            {
                permissions.Add(new Permission
                {
                    Id          = Guid.Parse($"00000000-0000-0000-0000-{permissionIndex:D12}"),
                    Name        = $"{action} {resource}",
                    Description = $"Permission to {action.ToLower()} {resource.ToLower()}",
                    Resource    = resource,
                    Action      = action,
                    IsActive    = true,
                    CreatedAt   = seedTimestamp
                });
                permissionIndex++;
            }

        modelBuilder.Entity<Permission>().HasData(permissions);

        // â”€â”€ Default Admin User â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        // Password placeholder is replaced at startup by DbInitializer with a
        // real BCrypt hash of "Admin@123". Change after first login.
        var adminUserId = Guid.Parse("99999999-9999-9999-9999-999999999999");
        modelBuilder.Entity<User>().HasData(new User
        {
            Id              = adminUserId,
            Email           = "admin@ENTERPRISEAPP.local",
            PasswordHash    = "$2a$11$xQdQ5ZXzZxZxZxZxZxZxZOZxZxZxZxZxZxZxZxZxZxZxZxZxZx",
            FirstName       = "System",
            LastName        = "Administrator",
            IsActive        = true,
            EmailVerified   = true,
            EmailVerifiedAt = seedTimestamp,
            CreatedAt       = seedTimestamp
        });

        // Assign SysAdmin role to the default admin user.
        modelBuilder.Entity<UserRole>().HasData(new UserRole
        {
            Id         = Guid.Parse("88888888-8888-8888-8888-888888888888"),
            UserId     = adminUserId,
            RoleId     = sysAdminRoleId,
            AssignedAt = seedTimestamp
        });

        // â”€â”€ Role â†’ Permission assignments â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        // SysAdmin: ALL 35 permissions.
        // Admin:    All except SystemConfig (last 5 permissions).
        // Manager/User/ReadOnly permissions are managed via the Admin UI.
        // IDs are fully static: {RolePrefix}-{index:D12}
        for (var i = 0; i < permissions.Count; i++)
            modelBuilder.Entity<RolePermission>().HasData(new RolePermission
            {
                Id           = Guid.Parse($"CCCCCCCC-CCCC-CCCC-CCCC-{(i + 1):D12}"),
                RoleId       = sysAdminRoleId,
                PermissionId = permissions[i].Id,
                AssignedAt   = seedTimestamp
            });

        // Admin gets all permissions except SystemConfig (indices 30-34, the last 5)
        var adminPermissions = permissions.Take(permissions.Count - 5).ToList();
        for (var i = 0; i < adminPermissions.Count; i++)
            modelBuilder.Entity<RolePermission>().HasData(new RolePermission
            {
                Id           = Guid.Parse($"DDDDDDDD-DDDD-DDDD-DDDD-{(i + 1):D12}"),
                RoleId       = adminRoleId,
                PermissionId = adminPermissions[i].Id,
                AssignedAt   = seedTimestamp
            });
    }
}
