using BpoTestTask.Domain.Constants;
using BpoTestTask.Domain.Entities;
using BpoTestTask.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BpoTestTask.Infrastructure.Persistence.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(
        AppDbContext context,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        await SeedPermissionsAsync(context, cancellationToken);
        await SeedAdminAsync(context, passwordHasher, configuration, logger, cancellationToken);
    }

    private static async Task SeedPermissionsAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        var existingCodes = await context.Permissions
            .Select(x => x.Code)
            .ToListAsync(cancellationToken);

        var permissionsToAdd = PermissionCodes.All
            .Where(code => !existingCodes.Contains(code))
            .Select(code => new Permission
            {
                Id = Guid.NewGuid(),
                Code = code,
                Name = code
            })
            .ToList();

        if (permissionsToAdd.Count == 0)
            return;

        context.Permissions.AddRange(permissionsToAdd);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedAdminAsync(
        AppDbContext context,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        var adminEmail = configuration["Seed:AdminEmail"] ?? "admin@local";
        var adminPassword = configuration["Seed:AdminPassword"] ?? "Admin123!";

        if (await context.Users.AnyAsync(x => x.Role == UserRole.Admin, cancellationToken))
            return;

        var admin = new User
        {
            Id = Guid.NewGuid(),
            Email = adminEmail,
            Name = "Administrator",
            Role = UserRole.Admin,
            PasswordHash = passwordHasher.HashPassword(null!, adminPassword)
        };

        var permissions = await context.Permissions
            .Where(x => PermissionCodes.DefaultAdmin.Contains(x.Code))
            .ToListAsync(cancellationToken);

        foreach (var permission in permissions)
        {
            admin.UserPermissions.Add(new UserPermission
            {
                UserId = admin.Id,
                PermissionId = permission.Id
            });
        }

        context.Users.Add(admin);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Seeded admin user with email {Email}", adminEmail);
    }
}
