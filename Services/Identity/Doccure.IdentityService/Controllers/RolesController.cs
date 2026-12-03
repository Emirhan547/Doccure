using Doccure.IdentityService.Dtos;
using Doccure.IdentityService.Services.RoleServices;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.IdentityService.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RolesController (IRoleService _service): ControllerBase
{
    public async Task<IActionResult> CreateRole(CreateRoleDto dto)
    {
        var result = await _service.CreateRoleAsync(dto);
        if (!result)
        {
            return BadRequest("Role already exists.");
        }
        return Ok("Role created successfully.");
    }
}
