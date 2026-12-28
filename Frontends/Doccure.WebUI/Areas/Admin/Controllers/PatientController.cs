using Doccure.WebUI.Dtos.PatientServices;
using Doccure.WebUI.Services.PatientServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class PatientController(IPatientService patientService, ILogger<PatientController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> PatientList(CancellationToken cancellationToken)
    {
        try
        {
            return View(await patientService.GetAllPatientsAsync(cancellationToken));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Admin patient list could not be loaded.");
            ViewBag.ApiError = exception is UnauthorizedAccessException && exception.Message == "403"
                ? "Hasta listesi yalnızca yönetici tarafından görüntülenebilir."
                : "Hasta servisine şu anda ulaşılamıyor.";
            return View(new List<ResultPatientDto>());
        }
    }
}
