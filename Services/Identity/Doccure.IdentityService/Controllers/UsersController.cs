using System.Security.Claims;
using Doccure.IdentityService.Dtos;
using Doccure.IdentityService.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.IdentityService.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UsersController(UserManager<AppUser> userManager) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(string id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var canReadAnyProfile = User.IsInRole("Admin") || User.IsInRole("Doctor");

        if (!canReadAnyProfile && !string.Equals(currentUserId, id, StringComparison.Ordinal))
        {
            return Forbid();
        }

        var user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        var result = new UserDetailsDto
        {
            Id = user.Id,
            Name = user.Name,
            Surname = user.Surname,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Gender = user.Gender,
            BirthDate = user.BirthDate,
            BloodGroup = user.BloodGroup,
            ImageUrl = user.ImageUrl,
            City = user.City,
            Address = user.Address
        };

        return Ok(result);
    }
}
