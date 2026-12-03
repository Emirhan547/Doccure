using Doccure.IdentityService.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Doccure.IdentityService.Services.RoleServices
{
    public class RoleService(RoleManager<IdentityRole> _roleManager) : IRoleService
    {
        public async Task<bool> CreateRoleAsync(CreateRoleDto dto)
        {
            var roleExist= await _roleManager.RoleExistsAsync(dto.RoleName);
            if(roleExist)
            {
                return false;
            }
            var role=new IdentityRole
            {
                Name= dto.RoleName
            };
          var result=  await _roleManager.CreateAsync(role);
            return result.Succeeded;
        }
    }
}
