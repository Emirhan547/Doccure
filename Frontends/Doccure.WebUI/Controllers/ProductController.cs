using Doccure.WebUI.Dtos.ProductDtos;
using Doccure.WebUI.Services.ProductServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Controllers;

[AllowAnonymous]
public sealed class ProductController(IProductService productService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> ProductList()
    {
        try
        {
            var values = await productService.GetAllProductsAsync();
            return View(values);
        }
        catch (Exception)
        {
            ViewBag.ApiError = "Ürün listesi şu anda yüklenemiyor.";
            return View(new List<ResultProductDto>());
        }
    }
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (id <= 0) return BadRequest();

        try
        {
            var product = await productService.GetProductByIdAsync(id);
            return View(product);
        }
        catch (HttpRequestException)
        {
            return NotFound();
        }
    }
}
