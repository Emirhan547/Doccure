using Doccure.IdentityService.Dtos;
using Doccure.IdentityService.Services.RoleServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.IdentityService.Controllers;

[Authorize(Policy = "AdminOnly")]
[Route("api/[controller]")]
[ApiController]
public class RolesController(IRoleService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateRole(CreateRoleDto dto)
    {
        var result = await service.CreateRoleAsync(dto);
        if (!result)
        {
            return Problem(
                title: "Role creation failed",
                detail: "The role already exists or could not be created.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpPost("assign")]
    public async Task<IActionResult> AssignRoleToUser(AssignRoleDto dto)
    {
        var result = await service.AssignRoleToUserAsync(dto);
        if (!result)
        {
            return Problem(
                title: "Role assignment failed",
                detail: "The user or role could not be found, or the role could not be assigned.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        return NoContent();
    }
}
