using Microsoft.AspNetCore.Authorization;
using Doccure.IdentityService.Dtos;
using Doccure.IdentityService.Services.AuthServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.IdentityService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistersController : ControllerBase
    {
        private readonly IAuthService _authService;
        public RegistersController(IAuthService authService)
        {
            _authService = authService;
        }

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
