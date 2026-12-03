using Doccure.WebUI.Dtos.AuthDtos;
using Doccure.WebUI.Services.RegisterServices;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Controllers
{
    public class RegisterController : Controller
    {
        private readonly IRegisterService _registerService;
        public RegisterController(IRegisterService registerService)
        {
            _registerService = registerService;
        }
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignUp(RegisterDto dto)
        {
            await _registerService.RegisterAsync(dto);
            return RedirectToAction("SignIn", "Login");
        }
    }
}
