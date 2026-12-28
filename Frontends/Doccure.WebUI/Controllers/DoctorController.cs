using Doccure.WebUI.Services.AdvancedSearchServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Controllers;

[AllowAnonymous]
[Route("Doctor")]
public sealed class DoctorController(
    IAdvancedSearchService advancedSearchService,
    ILogger<DoctorController> logger) : Controller
{
    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        if (id <= 0) return BadRequest();

        try
        {
            var doctor = await advancedSearchService.GetDoctorDataByIdAsync(id, cancellationToken);
            return doctor is null ? NotFound() : View(doctor);
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Arama indeksindeki doktor detayı yüklenemedi: {DoctorDataId}", id);
            TempData["Error"] = "Doktor bilgileri şu anda yüklenemiyor. Lütfen tekrar deneyin.";
            return RedirectToAction("Index", "AdvancedSearch");
        }
    }
}
