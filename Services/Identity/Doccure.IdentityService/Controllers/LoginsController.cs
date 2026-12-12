using Doccure.IdentityService.Dtos;
using Doccure.IdentityService.Services.AuthServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.IdentityService.Controllers;

[Route("api/[controller]")]
[ApiController]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class LoginsController(IAuthService authService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> UserLogin(LoginDto dto)
    {
        var tokenPair = await authService.LoginAsync(dto, HttpContext.RequestAborted);
        if (tokenPair is null)
        {
            return Problem(
                title: "Invalid credentials",
                detail: "The email address or password is incorrect.",
                statusCode: StatusCodes.Status401Unauthorized);
        }

        return Ok(tokenPair);
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken(RefreshTokenRequestDto dto)
    {
        var tokenPair = await authService.RefreshTokenAsync(dto.RefreshToken, HttpContext.RequestAborted);
        if (tokenPair is null)
        {
            return Problem(
                title: "Invalid refresh token",
                detail: "The refresh token is invalid, expired, revoked, or already used.",
                statusCode: StatusCodes.Status401Unauthorized);
        }

        return Ok(tokenPair);
    }

    [AllowAnonymous]
    [HttpPost("revoke")]
    public async Task<IActionResult> RevokeRefreshToken(RefreshTokenRequestDto dto)
    {
        var revoked = await authService.RevokeRefreshTokenAsync(dto.RefreshToken, HttpContext.RequestAborted);
        if (!revoked)
        {
            return Problem(
                title: "Invalid refresh token",
                detail: "The refresh token could not be revoked because it is invalid or no longer active.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        return NoContent();
    }
}
