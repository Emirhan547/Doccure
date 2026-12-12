using Microsoft.AspNetCore.Authorization;
using Doccure.PatientService.Services.PatientServices;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.PatientService.Controllers;

[Authorize(Policy = "AdminOrDoctor")]
[Route("api/[controller]")]
[ApiController]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;
    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllPatients()
    {
        var values = await _patientService.GetAllPatientsAsync();
        return Ok(values);
    }
}
