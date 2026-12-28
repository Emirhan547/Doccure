using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Doccure.PatientService.Services.PatientServices;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.PatientService.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class PatientsController(
    IPatientService patientService,
    ILogger<PatientsController> logger) : ControllerBase
{
    [Authorize(Policy = "AdminOnly")]
    [HttpGet]
    public async Task<IActionResult> GetAllPatients()
    {
        var values = await patientService.GetAllPatientsAsync();
        return Ok(values);
    }

    [HttpGet("{appUserId}/exists")]
    public async Task<IActionResult> PatientProfileExists(
        string appUserId,
        CancellationToken cancellationToken)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isPatient = User.IsInRole("Patient");
        var isPrivileged = User.IsInRole("Admin") || User.IsInRole("Doctor");

        if (isPatient && !string.Equals(currentUserId, appUserId, StringComparison.Ordinal))
            return Forbid();

        if (!isPatient && !isPrivileged)
            return Forbid();

        var exists = await patientService.ExistsByAppUserIdAsync(appUserId, cancellationToken);
        return exists ? Ok(true) : NotFound();
    }


    [Authorize(Roles = "Doctor")]
    [HttpGet("mine")]
    public async Task<IActionResult> GetMyPatients(CancellationToken cancellationToken)
    {
        logger.LogInformation("GET /api/patients/mine reached PatientService.");

        var patients = await patientService.GetMyPatientsAsync(cancellationToken);

        logger.LogInformation(
            "GET /api/patients/mine completed. Returned patient count: {PatientCount}.",
            patients.Count);

        return Ok(patients);
    }

    // Creates the service-owned patient profile on first use. The AppUserId is
    // always taken from the authenticated JWT, never from the request body.
    [Authorize(Roles = "Patient")]
    [HttpPost("me/profile")]
    public async Task<IActionResult> EnsureMyPatientProfile(CancellationToken cancellationToken)
    {
        var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(appUserId))
            return Unauthorized();

        var patientId = await patientService.EnsureProfileExistsAsync(appUserId, cancellationToken);
        return Ok(new { patientId });
    }

    // Returns the internal Patient.Id that belongs to the authenticated Identity user.
    // The caller cannot choose another patient's ID.
    [Authorize(Roles = "Patient")]
    [HttpGet("me/market-id")]
    public async Task<IActionResult> GetMyMarketPatientId(CancellationToken cancellationToken)
    {
        var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(appUserId))
        {
            return Unauthorized();
        }

        var patientId = await patientService.GetPatientIdByAppUserIdAsync(
            appUserId,
            cancellationToken);

        return patientId is null
            ? NotFound(new { message = "No patient profile is associated with the authenticated user." })
            : Ok(new { patientId = patientId.Value });
    }
}
