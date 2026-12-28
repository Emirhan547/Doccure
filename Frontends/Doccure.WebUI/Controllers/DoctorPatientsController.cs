using Doccure.WebUI.Services.AppointmentServices;
using Doccure.WebUI.Services.PatientServices;
using Doccure.WebUI.Services.PrescriptionServices;
using Doccure.WebUI.ViewModels.DoctorPatients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Controllers;

[Authorize(Roles = "Doctor")]
[Route("DoctorPatients")]
public sealed class DoctorPatientsController(
    IPatientService patientService,
    IAppointmentService appointmentService,
    IPrescriptionService prescriptionService,
    ILogger<DoctorPatientsController> logger) : Controller
{
    [HttpGet("")]
    [HttpGet("Index")]
    public async Task<IActionResult> Index(string? q, CancellationToken cancellationToken)
    {
        try
        {
            var patients = await patientService.GetMyPatientsAsync(cancellationToken);
            var search = q?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(search))
            {
                patients = patients.Where(patient =>
                    (patient.FullName?.Contains(search, StringComparison.CurrentCultureIgnoreCase) ?? false) ||
                    (patient.Email?.Contains(search, StringComparison.CurrentCultureIgnoreCase) ?? false) ||
                    (patient.PhoneNumber?.Contains(search, StringComparison.CurrentCultureIgnoreCase) ?? false))
                    .ToList();
            }

            return View(new DoctorPatientIndexViewModel
            {
                Patients = patients,
                SearchTerm = search
            });
        }
        catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException or InvalidDataException)
        {
            logger.LogWarning(exception, "Doktorun hasta listesi yüklenemedi.");
            TempData["Error"] = "Hasta listeniz şu anda yüklenemiyor. PatientService ve AppointmentService durumunu kontrol edin.";
            return View(new DoctorPatientIndexViewModel { SearchTerm = q?.Trim() ?? string.Empty });
        }
    }

    [HttpGet("Details/{appUserId}")]
    public async Task<IActionResult> Details(string appUserId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(appUserId))
            return BadRequest();

        try
        {
            // First verify that the user appears in this doctor's own patient list.
            var patients = await patientService.GetMyPatientsAsync(cancellationToken);
            var patient = patients.FirstOrDefault(x =>
                string.Equals(x.AppUserId, appUserId, StringComparison.Ordinal));
            if (patient is null)
                return NotFound();

            // AppointmentService's /mine endpoint is independently doctor-scoped.
            var appointments = await appointmentService.GetMineAsync(cancellationToken);
            var patientAppointments = appointments
                .Where(x => string.Equals(x.PatientId, appUserId, StringComparison.Ordinal))
                .OrderByDescending(x => x.AppointmentDate)
                .ToList();

            // PrescriptionService filters this patient's prescriptions to the current doctor.
            var prescriptions = await prescriptionService.GetByPatientIdAsync(appUserId, cancellationToken);

            return View(new DoctorPatientDetailsViewModel
            {
                Patient = patient,
                Appointments = patientAppointments,
                Prescriptions = prescriptions.OrderByDescending(x => x.CreatedDate).ToList()
            });
        }
        catch (UnauthorizedAccessException exception)
        {
            return exception.Message == "403" ? Forbid() : Challenge();
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Hasta detayları yüklenemedi: {AppUserId}", appUserId);
            TempData["Error"] = "Hasta detayları şu anda yüklenemiyor.";
            return RedirectToAction(nameof(Index));
        }
    }
}
