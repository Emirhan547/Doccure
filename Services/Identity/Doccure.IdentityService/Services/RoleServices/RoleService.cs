using Doccure.IdentityService.Dtos;
using Doccure.IdentityService.Entities;
using Microsoft.AspNetCore.Identity;

namespace Doccure.IdentityService.Services.RoleServices;

public class RoleService(
    RoleManager<IdentityRole> roleManager,
    UserManager<AppUser> userManager) : IRoleService
{
    public async Task<bool> CreateRoleAsync(CreateRoleDto dto)
    {
        if (await roleManager.RoleExistsAsync(dto.RoleName))
        {
            return false;
        }

        var role = new IdentityRole(dto.RoleName.Trim());
        var result = await roleManager.CreateAsync(role);
        return result.Succeeded;
    }

    public async Task<bool> AssignRoleToUserAsync(AssignRoleDto dto)
    {
        var user = await userManager.FindByIdAsync(dto.UserId);
        if (user is null || !await roleManager.RoleExistsAsync(dto.RoleName))
        {
            return false;
        }

        if (await userManager.IsInRoleAsync(user, dto.RoleName))
        {
            return true;
        }

        var result = await userManager.AddToRoleAsync(user, dto.RoleName);
        return result.Succeeded;
    }
}
