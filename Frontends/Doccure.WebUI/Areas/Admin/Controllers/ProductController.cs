using Microsoft.AspNetCore.Authorization;
using Doccure.WebUI.Dtos.ProductDtos;
using Doccure.WebUI.Services.ProductServices;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class ProductController(IProductService productService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> ProductList()
    {
        try
        {
            return View(await productService.GetAllProductsAsync());
        }
        catch (Exception ex)
        {
            ViewBag.ApiError = GetUserMessage(ex);
            return View(new List<ResultProductDto>());
        }
    }

    [HttpGet]
    public IActionResult CreateProduct() => View(new CreateProductDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProduct(CreateProductDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        try
        {
            await productService.CreateProductAsync(dto);
            TempData["SuccessMessage"] = "Ürün başarıyla eklendi.";
            return RedirectToAction(nameof(ProductList));
        }
        catch (Exception ex)
        {
            if (IsUnauthorized(ex)) return RedirectToAction("SignIn", "Login", new { area = "" });
            if (IsForbidden(ex))
            {
                TempData["ErrorMessage"] = "Bu işlem için yönetici yetkisi gerekiyor.";
                return RedirectToAction(nameof(ProductList));
            }
            ModelState.AddModelError(string.Empty, GetUserMessage(ex));
            return View(dto);
        }
    }

    [HttpGet]
    public async Task<IActionResult> UpdateProduct(int id)
    {
        try
        {
            var value = await productService.GetProductByIdAsync(id);
            return View(new UpdateProductDto
            {
                ProductId = value.ProductId,
                ProductName = value.ProductName,
                Price = value.Price,
                Category = value.Category,
                ImageUrl = value.ImageUrl,
                Status = value.Status
            });
        }
        catch (Exception ex)
        {
            if (IsUnauthorized(ex)) return RedirectToAction("SignIn", "Login", new { area = "" });
            TempData["ErrorMessage"] = IsForbidden(ex)
                ? "Bu işlem için yönetici yetkisi gerekiyor."
                : GetUserMessage(ex);
            return RedirectToAction(nameof(ProductList));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProduct(UpdateProductDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        try
        {
            await productService.UpdateProductAsync(dto);
            TempData["SuccessMessage"] = "Ürün bilgileri güncellendi.";
            return RedirectToAction(nameof(ProductList));
        }
        catch (Exception ex)
        {
            if (IsUnauthorized(ex)) return RedirectToAction("SignIn", "Login", new { area = "" });
            if (IsForbidden(ex))
            {
                TempData["ErrorMessage"] = "Bu işlem için yönetici yetkisi gerekiyor.";
                return RedirectToAction(nameof(ProductList));
            }
            ModelState.AddModelError(string.Empty, GetUserMessage(ex));
            return View(dto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        try
        {
            await productService.DeleteProductAsync(id);
            TempData["SuccessMessage"] = "Ürün kaydı silindi.";
        }
        catch (Exception ex)
        {
            if (IsUnauthorized(ex)) return RedirectToAction("SignIn", "Login", new { area = "" });
            TempData["ErrorMessage"] = IsForbidden(ex)
                ? "Bu işlem için yönetici yetkisi gerekiyor."
                : GetUserMessage(ex);
        }
        return RedirectToAction(nameof(ProductList));
    }

    private static bool IsUnauthorized(Exception ex) =>
        ex is UnauthorizedAccessException && ex.Message == "401";

    private static bool IsForbidden(Exception ex) =>
        ex is UnauthorizedAccessException && ex.Message == "403";

    private static string GetUserMessage(Exception ex) => ex switch
    {
        UnauthorizedAccessException when ex.Message == "403" => "Bu işlem için yönetici yetkisi gerekiyor.",
        UnauthorizedAccessException when ex.Message == "401" => "Oturumunuz sona ermiş. Lütfen yeniden giriş yapın.",
        HttpRequestException => "Ürün servisine şu anda ulaşılamıyor. Lütfen daha sonra tekrar deneyin.",
        _ => "İşlem sırasında beklenmeyen bir hata oluştu."
    };
}
