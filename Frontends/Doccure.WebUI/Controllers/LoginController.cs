using Doccure.WebUI.Dtos.LoginDtos;
using Doccure.WebUI.Infrastructure.Authentication;
using Doccure.WebUI.Services.LoginServices;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Controllers;

public sealed class LoginController(
    ILoginService loginService,
    ILogger<LoginController> logger) : Controller
{
    [HttpGet]
    public IActionResult SignIn(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        ViewBag.ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : null;
        return View(new LoginDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignIn(
        LoginDto loginDto,
        string? returnUrl,
        CancellationToken cancellationToken)
    {
        ViewBag.ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : null;

        if (!ModelState.IsValid)
        {
            return View(loginDto);
        }

        try
        {
            var tokenPair = await loginService.LoginAsync(loginDto, cancellationToken);
            if (tokenPair is null)
            {
                ViewBag.LoginError = "E-posta adresi veya şifre hatalı.";
                return View(loginDto);
            }

            var principal = JwtClaimsPrincipalFactory.Create(tokenPair.AccessToken);
            HttpContext.Session.Clear();
            HttpContext.Session.SetString("JwtToken", tokenPair.AccessToken);
            HttpContext.Session.SetString("RefreshToken", tokenPair.RefreshToken);
            HttpContext.Session.SetString("AccessTokenExpiresAtUtc", tokenPair.AccessTokenExpiresAtUtc.ToString("O"));
            HttpContext.Session.SetString("RefreshTokenExpiresAtUtc", tokenPair.RefreshTokenExpiresAtUtc.ToString("O"));

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = false,
                    ExpiresUtc = new DateTimeOffset(DateTime.SpecifyKind(
                        tokenPair.RefreshTokenExpiresAtUtc,
                        DateTimeKind.Utc))
                });

            if (principal.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Home", new { area = "Admin" });
            }

            if (principal.IsInRole("Patient") && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl!);
            }

            var landing = principal.IsInRole("Doctor") || principal.IsInRole("Patient")
                ? Url.Action("Index", "Dashboard")
                : Url.Action("Index", "Home");

            return Redirect(landing ?? "/");
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "Identity API login request failed.");
            ViewBag.LoginError = "Giriş servisine şu anda ulaşılamıyor. Lütfen tekrar deneyin.";
            return View(loginDto);
        }
        catch (InvalidDataException exception)
        {
            logger.LogError(exception, "Identity API returned an invalid token response.");
            ViewBag.LoginError = "Giriş servisinden geçersiz bir yanıt alındı.";
            return View(loginDto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignOut(CancellationToken cancellationToken)
    {
        var refreshToken = HttpContext.Session.GetString("RefreshToken");
        try
        {
            if (!string.IsNullOrWhiteSpace(refreshToken))
            {
                await loginService.RevokeRefreshTokenAsync(refreshToken, cancellationToken);
            }
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Refresh token revocation failed during sign-out.");
        }
        finally
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        return RedirectToAction(nameof(SignIn));
    }
}
