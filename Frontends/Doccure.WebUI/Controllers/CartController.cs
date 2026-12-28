using Doccure.WebUI.Dtos.CartDtos;
using Doccure.WebUI.Services.CartServices;
using Doccure.WebUI.ViewModels.Cart;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Controllers;

[Authorize(Roles = "Patient")]
public sealed class CartController(ICartService cartService, ILogger<CartController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            return View(new CartViewModel { Items = await cartService.GetMyCartAsync(cancellationToken) });
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Patient cart could not be loaded.");
            ViewBag.ApiError = GetUserMessage(exception);
            return View(new CartViewModel());
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1, CancellationToken cancellationToken = default)
    {
        try
        {
            await cartService.AddItemAsync(productId, quantity, cancellationToken);
            TempData["SuccessMessage"] = "Ürün sepetinize eklendi.";
        }
        catch (Exception exception)
        {
            TempData["ErrorMessage"] = GetUserMessage(exception);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int productId, CancellationToken cancellationToken)
    {
        try
        {
            await cartService.RemoveItemAsync(productId, cancellationToken);
            TempData["SuccessMessage"] = "Ürün sepetten çıkarıldı.";
        }
        catch (Exception exception)
        {
            TempData["ErrorMessage"] = GetUserMessage(exception);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear(CancellationToken cancellationToken)
    {
        try
        {
            await cartService.ClearAsync(cancellationToken);
            TempData["SuccessMessage"] = "Sepet temizlendi.";
        }
        catch (Exception exception)
        {
            TempData["ErrorMessage"] = GetUserMessage(exception);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Checkout(CancellationToken cancellationToken)
    {
        try
        {
            var items = await cartService.GetMyCartAsync(cancellationToken);
            if (items.Count == 0)
            {
                TempData["ErrorMessage"] = "Sepetiniz boş.";
                return RedirectToAction(nameof(Index));
            }
            return View(new CheckoutViewModel { Items = items });
        }
        catch (Exception exception)
        {
            TempData["ErrorMessage"] = GetUserMessage(exception);
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.Items = await LoadCartItemsOrEmptyAsync(cancellationToken);
            return View(model);
        }

        try
        {
            await cartService.CheckoutAsync(model.BlockNo, model.FloorNo, model.RoomNo, cancellationToken);
            TempData["SuccessMessage"] = "Siparişiniz oluşturuldu. Siparişlerim ekranından durumunu takip edebilirsiniz.";
            return RedirectToAction("MyOrders", "Order");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Checkout failed for current patient.");
            ModelState.AddModelError(string.Empty, GetUserMessage(exception));
            model.Items = await LoadCartItemsOrEmptyAsync(cancellationToken);
            return View(model);
        }
    }

    private async Task<List<CartItemDto>> LoadCartItemsOrEmptyAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await cartService.GetMyCartAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Cart could not be reloaded while rendering checkout validation.");
            return [];
        }
    }

    private static string GetUserMessage(Exception exception) => exception switch
    {
        UnauthorizedAccessException when exception.Message == "401" => "Oturumunuz sona erdi. Lütfen yeniden giriş yapın.",
        UnauthorizedAccessException when exception.Message == "403" => "Bu işlem için hasta hesabıyla giriş yapmalısınız.",
        HttpRequestException httpException
     when httpException.StatusCode == System.Net.HttpStatusCode.NotFound
     => "Ürün artık satışta olmayabilir veya sepet kaydı bulunamadı.",
        HttpRequestException => "Alışveriş servisine şu anda ulaşılamıyor.",
        InvalidDataException => "Hasta profiliniz bulunamadı. Sepet kullanabilmek için hasta profilinizin oluşturulmuş olması gerekiyor.",
        KeyNotFoundException => "Sepetinizdeki ürünlerden biri artık satışta değil.",
        _ => exception.Message.Contains("patient profile", StringComparison.OrdinalIgnoreCase)
            ? "Hasta profiliniz bulunamadı. Hasta profiliniz oluşturulduktan sonra tekrar deneyin."
            : "Sepet işlemi tamamlanamadı. Lütfen tekrar deneyin."
    };
}
