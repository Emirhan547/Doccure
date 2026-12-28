using System.Security.Claims;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authorization;
using Doccure.PrescriptionService.Dtos.PrescriptionDtos;
using Doccure.PrescriptionService.Services.PrescriptionServices;
using Doccure.PrescriptionService.Services.PrescriptionAccess;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.PrescriptionService.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public sealed class PrescriptionsController(
    IPrescriptionService prescriptionService,
    IPrescriptionAccessResolver accessResolver) : ControllerBase
{
    [Authorize(Policy = "AdminOrDoctor")]
    [HttpPost]
    public async Task<IActionResult> CreatePrescription(
        [FromBody] CreatePrescriptionDto request,
        CancellationToken cancellationToken)
    {
        var accessToken = GetAccessToken();
        if (accessToken is null) return Unauthorized();

        var appointment = await accessResolver.GetAppointmentAsync(
            request.AppointmentId, accessToken, cancellationToken);
        if (appointment is null) return NotFound("Randevu bulunamadı.");

        if (!IsPrescriptionEligible(appointment.Status))
        {
            return Conflict(new
            {
                message = "Reçete yalnızca onaylanmış veya tamamlanmış randevular için oluşturulabilir."
            });
        }

        if (await prescriptionService.GetByAppointmentIdAsync(appointment.AppointmentId) is not null)
            return Conflict(new { message = "Bu randevu için zaten bir reçete oluşturulmuş." });

        if (!User.IsInRole("Admin"))
        {
            var currentDoctorId = await accessResolver.GetCurrentDoctorIdAsync(
                accessToken, cancellationToken);
            if (string.IsNullOrWhiteSpace(currentDoctorId) ||
                !string.Equals(currentDoctorId?.Trim(), appointment.DoctorId?.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }
        }

        // DoctorId and PatientId are derived from trusted services, never from the request body.
        var trustedRequest = new CreatePrescriptionDto
        {
            AppointmentId = appointment.AppointmentId,
            DoctorId = appointment.DoctorId,
            PatientId = appointment.PatientId,
            PrescriptionItems = request.PrescriptionItems
        };

        await prescriptionService.CreateAsync(trustedRequest);
        return CreatedAtAction(
            nameof(GetByAppointmentId),
            new { appointmentId = appointment.AppointmentId },
            new { message = "Reçete başarıyla oluşturuldu.", appointmentId = appointment.AppointmentId });
    }

    [Authorize(Roles = "Doctor")]
    [HttpGet("mine")]
    public async Task<IActionResult> GetMyPrescriptions(CancellationToken cancellationToken)
    {
        var doctorId = await GetCurrentDoctorIdAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(doctorId))
            return Forbid();

        var prescriptions = await prescriptionService.GetByDoctorIdAsync(doctorId);
        return Ok(prescriptions);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var value = await prescriptionService.GetByIdAsync(id);
        if (value is null) return NotFound("Reçete bulunamadı.");
        if (!await CanReadPrescriptionAsync(value.DoctorId, value.PatientId, cancellationToken))
            return Forbid();
        return Ok(value);
    }

    [HttpGet("ByAppointmentId/{appointmentId:int}")]
    public async Task<IActionResult> GetByAppointmentId(
        int appointmentId,
        CancellationToken cancellationToken)
    {
        var value = await prescriptionService.GetByAppointmentIdAsync(appointmentId);
        if (value is null) return NotFound("Reçete bulunamadı.");
        if (!await CanReadPrescriptionAsync(value.DoctorId, value.PatientId, cancellationToken))
            return Forbid();
        return Ok(value);
    }

    [HttpGet("ByPatientId/{patientId}")]
    public async Task<IActionResult> GetByPatientId(
        string patientId,
        CancellationToken cancellationToken)
    {
        if (User.IsInRole("Patient"))
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            if (string.IsNullOrWhiteSpace(currentUserId))
                return Unauthorized();

            if (!string.Equals(currentUserId, patientId, StringComparison.Ordinal))
                return Forbid();

            return Ok(await prescriptionService.GetByPatientIdAsync(currentUserId));
        }

        var values = await prescriptionService.GetByPatientIdAsync(patientId);
        if (User.IsInRole("Admin")) return Ok(values);

        var doctorId = await GetCurrentDoctorIdAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(doctorId)) return Forbid();

        return Ok(values.Where(value =>
            string.Equals(value.DoctorId?.Trim(), doctorId?.Trim(), StringComparison.OrdinalIgnoreCase)));
    }

    private async Task<bool> CanReadPrescriptionAsync(
        string prescriptionDoctorId,
        string prescriptionPatientId,
        CancellationToken cancellationToken)
    {
        if (User.IsInRole("Admin")) return true;

        if (User.IsInRole("Patient"))
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");
            return !string.IsNullOrWhiteSpace(currentUserId) &&
                string.Equals(currentUserId, prescriptionPatientId, StringComparison.Ordinal);
        }

        if (User.IsInRole("Doctor"))
        {
            var currentDoctorId = await GetCurrentDoctorIdAsync(cancellationToken);
            return !string.IsNullOrWhiteSpace(currentDoctorId) &&
                string.Equals(currentDoctorId?.Trim(), prescriptionDoctorId?.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }

    private Task<string?> GetCurrentDoctorIdAsync(CancellationToken cancellationToken)
    {
        var token = GetAccessToken();
        return token is null
            ? Task.FromResult<string?>(null)
            : accessResolver.GetCurrentDoctorIdAsync(token, cancellationToken);
    }

    private static bool IsPrescriptionEligible(string? status) =>
        string.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase);

    private string? GetAccessToken()
    {
        var header = Request.Headers.Authorization.ToString();
        return AuthenticationHeaderValue.TryParse(header, out var authorization) &&
            string.Equals(authorization.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase)
                ? authorization.Parameter
                : null;
    }
}
