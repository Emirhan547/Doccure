using Doccure.WebUI.Dtos.AuthDtos;
using Doccure.WebUI.Services.RegisterServices;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Controllers;

public sealed class RegisterController(
    IRegisterService registerService,
    ILogger<RegisterController> logger) : Controller
{
    [HttpGet]
    public IActionResult SignUp()
    {
        return View("Index", new RegisterDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignUp(
        RegisterDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", dto);
        }

        try
        {
            var isRegistered = await registerService.RegisterAsync(dto, cancellationToken);
            if (!isRegistered)
            {
                ViewBag.RegisterError =
                    "Kayıt tamamlanamadı. E-posta/kullanıcı adı kullanımda olabilir veya bilgiler geçersiz olabilir.";
                return View("Index", dto);
            }

            TempData["RegisterSuccess"] = "Kaydınız başarıyla oluşturuldu. Giriş yapabilirsiniz.";
            return RedirectToAction("SignIn", "Login");
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "Identity API registration request failed.");
            ViewBag.RegisterError = "Kayıt servisine şu anda ulaşılamıyor. Lütfen tekrar deneyin.";
            return View("Index", dto);
        }
    }
}
