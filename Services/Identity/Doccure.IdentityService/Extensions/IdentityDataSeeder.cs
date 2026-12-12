using Doccure.IdentityService.Entities;
using Microsoft.AspNetCore.Identity;

namespace Doccure.IdentityService.Extensions;

public static class IdentityDataSeeder
{
    private static readonly string[] DefaultRoles = ["Admin", "Doctor", "Patient"];

    public static async Task SeedIdentityRolesAsync(this IServiceProvider services, IConfiguration configuration)
    {
        await using var scope = services.CreateAsyncScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("IdentityDataSeeder");

        foreach (var roleName in DefaultRoles)
        {
            if (await roleManager.RoleExistsAsync(roleName))
            {
                continue;
            }

            var result = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not seed role '{roleName}': {string.Join(", ", result.Errors.Select(error => error.Description))}");
            }
        }

        // Optional bootstrap: register the user first, then set BootstrapAdmin:Email in User Secrets.
        var bootstrapAdminEmail = configuration["BootstrapAdmin:Email"];
        if (string.IsNullOrWhiteSpace(bootstrapAdminEmail))
        {
            return;
        }

        var bootstrapAdmin = await userManager.FindByEmailAsync(bootstrapAdminEmail.Trim());
        if (bootstrapAdmin is null)
        {
            logger.LogWarning("Bootstrap admin email {Email} was not found. No account was promoted.", bootstrapAdminEmail);
            return;
        }

        if (!await userManager.IsInRoleAsync(bootstrapAdmin, "Admin"))
        {
            var result = await userManager.AddToRoleAsync(bootstrapAdmin, "Admin");
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not promote bootstrap admin: {string.Join(", ", result.Errors.Select(error => error.Description))}");
            }
        }
    }
}
