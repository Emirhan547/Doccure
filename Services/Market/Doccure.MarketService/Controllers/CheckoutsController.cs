using Microsoft.AspNetCore.Authorization;
using Doccure.MarketService.Services.CheckoutServices;
using Doccure.MarketService.Services.PatientIdentity;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.MarketService.Controllers;

[Authorize(Roles = "Patient")]
[Route("api/[controller]")]
[ApiController]
public class CheckoutsController(
    ICheckoutService checkoutService,
    ICurrentPatientResolver currentPatientResolver) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Checkout(
        [FromQuery] string blockNo,
        [FromQuery] string floorNo,
        [FromQuery] string roomNo,
        CancellationToken cancellationToken)
    {
        // Patient identity is resolved from the authenticated token; it is never accepted from the client.
        var currentPatientId = await currentPatientResolver.ResolveAsync(cancellationToken);

        // Use the authenticated Identity claims for the patient's name; do not trust a client-supplied name.
        var firstName = User.FindFirst("name")?.Value;
        var surname = User.FindFirst("surname")?.Value;
        var authenticatedPatientName = string.Join(" ", new[] { firstName, surname }
            .Where(value => !string.IsNullOrWhiteSpace(value)));

        if (string.IsNullOrWhiteSpace(authenticatedPatientName))
        {
            return Forbid();
        }

        var result = await checkoutService.CheckoutAsync(
            currentPatientId,
            authenticatedPatientName,
            blockNo,
            floorNo,
            roomNo,
            cancellationToken);

        if (!result)
        {
            return BadRequest("Sipariş oluşturulamadı veya sepet boş.");
        }

        return Ok("Sipariş başarıyla oluşturuldu.");
    }
}
