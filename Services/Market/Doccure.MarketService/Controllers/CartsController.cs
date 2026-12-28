using Microsoft.AspNetCore.Authorization;
using Doccure.MarketService.Dtos.CartDtos;
using Doccure.MarketService.Services.CartServices;
using Doccure.MarketService.Services.PatientIdentity;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.MarketService.Controllers;

[Authorize(Roles = "Patient")]
[Route("api/[controller]")]
[ApiController]
public class CartsController(
    ICartService cartService,
    ICurrentPatientResolver currentPatientResolver) : ControllerBase
{
    [HttpPost("add")]
    public async Task<IActionResult> AddItemToCart(
        int patientId,
        [FromBody] CartItemDto item,
        CancellationToken cancellationToken)
    {
        var currentPatientId = await currentPatientResolver.ResolveAsync(cancellationToken);
        if (patientId != currentPatientId)
        {
            return Forbid();
        }

        await cartService.AddItemToCartAsync(currentPatientId, item);
        return Ok("Ürün sepete eklendi");
    }

    [HttpGet("{patientId:int}")]
    public async Task<IActionResult> GetCart(int patientId, CancellationToken cancellationToken)
    {
        var currentPatientId = await currentPatientResolver.ResolveAsync(cancellationToken);
        if (patientId != currentPatientId)
        {
            return Forbid();
        }

        var values = await cartService.GetCartAsync(currentPatientId);
        return Ok(values);
    }

    [HttpDelete("{patientId:int}/{productId:int}")]
    public async Task<IActionResult> RemoveItem(
        int patientId,
        int productId,
        CancellationToken cancellationToken)
    {
        var currentPatientId = await currentPatientResolver.ResolveAsync(cancellationToken);
        if (patientId != currentPatientId)
        {
            return Forbid();
        }

        await cartService.RemoveItemAsync(currentPatientId, productId);
        return Ok("Ürün sepetten kaldırıldı");
    }

    [HttpDelete("clear/{patientId:int}")]
    public async Task<IActionResult> ClearCart(int patientId, CancellationToken cancellationToken)
    {
        var currentPatientId = await currentPatientResolver.ResolveAsync(cancellationToken);
        if (patientId != currentPatientId)
        {
            return Forbid();
        }

        await cartService.ClearCartAsync(currentPatientId);
        return Ok("Sepet temizlendi");
    }
}
