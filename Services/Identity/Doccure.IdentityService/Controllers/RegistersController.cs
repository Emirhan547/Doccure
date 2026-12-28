using Microsoft.AspNetCore.Authorization;
using Doccure.IdentityService.Dtos;
using Doccure.IdentityService.Services.AuthServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.IdentityService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistersController(IAuthService _authService) : ControllerBase
    {
        

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> CreateRegister(RegisterDto registerDto)
        {
            var result = await _authService.RegisterAsync(registerDto);

            if (!result)
                return Problem(title: "Registration failed", detail: "The user could not be created. Check the supplied values and password requirements.", statusCode: StatusCodes.Status400BadRequest);

            return Ok("Kayıt başarılı");
        }
    }
}
