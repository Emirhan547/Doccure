using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Doccure.IdentityService.Dtos;
using Doccure.IdentityService.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.IdentityService.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UsersController(UserManager<AppUser> userManager, IConfiguration configuration) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(string id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var canReadAnyProfile = User.IsInRole("Admin");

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
    // Service-to-service lookup used by PatientService after it has independently
    // established that the current doctor has appointments with these patients.
    // This endpoint is not exposed to end users: it requires the shared internal key.
    [AllowAnonymous]
    [HttpPost("internal/batch")]
    public async Task<IActionResult> GetUsersByIdsForInternalService(
        [FromBody] InternalUserLookupRequest request,
        CancellationToken cancellationToken)
    {
        var expectedKey = configuration["InternalService:ApiKey"];
        var providedKey = Request.Headers["X-Doccure-Service-Key"].ToString();
        if (string.IsNullOrWhiteSpace(expectedKey))
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { message = "Internal service authentication is not configured." });

        var expectedBytes = Encoding.UTF8.GetBytes(expectedKey);
        var providedBytes = Encoding.UTF8.GetBytes(providedKey);
        if (providedBytes.Length == 0 ||
            !CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes))
            return Unauthorized();

        var userIds = (request.UserIds ?? [])
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Select(id => id.Trim())
            .Distinct(StringComparer.Ordinal)
            .Take(201)
            .ToList();

        if (userIds.Count == 0 || userIds.Count > 200)
            return BadRequest(new { message = "Between 1 and 200 user IDs are required." });

        var results = new List<UserDetailsDto>(userIds.Count);
        foreach (var id in userIds)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var user = await userManager.FindByIdAsync(id);
            if (user is null)
                continue;

            results.Add(new UserDetailsDto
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
            });
        }

        return Ok(results);
    }

}
