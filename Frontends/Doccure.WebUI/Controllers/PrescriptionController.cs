using System.Net;
using System.Security.Claims;
using Doccure.WebUI.Dtos.PrescriptionDtos;
using Doccure.WebUI.Dtos.PatientServices;
using Doccure.WebUI.Services.AppointmentServices;
using Doccure.WebUI.Services.PrescriptionServices;
using Doccure.WebUI.Services.PatientServices;
using Doccure.WebUI.ViewModels.Prescription;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Controllers;

[Authorize]
[Route("Prescription")]
public sealed class PrescriptionController(
    IPrescriptionService prescriptionService,
    IAppointmentService appointmentService,
    IPatientService patientService,
    ILogger<PrescriptionController> logger) : Controller
{
    [HttpGet("")]
    [HttpGet("Index")]
    [Authorize(Roles = "Patient,Doctor")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            if (User.IsInRole("Doctor"))
            {
                // The doctor patient-details screen already uses the patient-scoped endpoint
                // successfully. Load the doctor's own patient list first, then use that same
                // server-side doctor-filtered endpoint as a safe fallback for the index.
                var patients = await patientService.GetMyPatientsAsync(cancellationToken);
                var patientNames = patients
                    .Where(x => !string.IsNullOrWhiteSpace(x.AppUserId))
                    .GroupBy(x => x.AppUserId, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(
                        group => group.Key,
                        group => string.IsNullOrWhiteSpace(group.First().FullName)
                            ? "Hasta"
                            : group.First().FullName,
                        StringComparer.OrdinalIgnoreCase);

                var prescriptions = await GetDoctorPrescriptionsAsync(patients, cancellationToken);

                return View("DoctorIndex", new DoctorPrescriptionIndexViewModel
                {
                    Prescriptions = prescriptions.OrderByDescending(x => x.CreatedDate).ToList(),
                    PatientNames = patientNames
                });
            }

            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId)) return Challenge();

            var patientPrescriptions = await prescriptionService.GetByPatientIdAsync(userId, cancellationToken);
            return View(patientPrescriptions.OrderByDescending(x => x.CreatedDate).ToList());
        }
        catch (UnauthorizedAccessException exception)
        {
            return exception.Message == "403" ? Forbid() : Challenge();
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Reçete listesi yüklenemedi.");
            TempData["Error"] = GetSafeErrorMessage(exception);
            if (User.IsInRole("Doctor"))
                return View("DoctorIndex", new DoctorPrescriptionIndexViewModel());
            return View(new List<ResultPrescriptionDto>());
        }
    }

    [HttpGet("ByAppointment/{appointmentId:int}")]
    public async Task<IActionResult> ByAppointment(int appointmentId, CancellationToken cancellationToken)
    {
        if (appointmentId <= 0) return BadRequest();

        try
        {
            // AppointmentService checks the current patient's or doctor's ownership.
            var appointment = await appointmentService.GetByIdAsync(appointmentId, cancellationToken);
            if (appointment is null) return NotFound();

            var prescription = await prescriptionService.GetByAppointmentIdAsync(appointmentId, cancellationToken);
            var patientName = User.Identity?.Name;
            if (User.IsInRole("Doctor"))
            {
                var patients = await patientService.GetMyPatientsAsync(cancellationToken);
                patientName = patients.FirstOrDefault(x =>
                    string.Equals(x.AppUserId, appointment.PatientId, StringComparison.Ordinal))?.FullName;
            }

            return View(new AppointmentPrescriptionViewModel
            {
                Appointment = appointment,
                Prescription = prescription,
                PatientName = patientName,
                CanCreate = prescription is null &&
                    (User.IsInRole("Admin") || User.IsInRole("Doctor")) &&
                    IsPrescriptionEligible(appointment.Status)
            });
        }
        catch (UnauthorizedAccessException exception)
        {
            return exception.Message == "403" ? Forbid() : Challenge();
        }
        catch (HttpRequestException exception) when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            return NotFound();
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Randevu reçetesi yüklenemedi: {AppointmentId}", appointmentId);
            TempData["Error"] = "Reçete servisine şu anda ulaşılamıyor.";
            return RedirectToAction("Details", "Appointment", new { id = appointmentId });
        }
    }

    [HttpGet("Create/{appointmentId:int}")]
    [Authorize(Roles = "Admin,Doctor")]
    public async Task<IActionResult> Create(int appointmentId, CancellationToken cancellationToken)
    {
        if (appointmentId <= 0) return BadRequest();

        try
        {
            var appointment = await appointmentService.GetByIdAsync(appointmentId, cancellationToken);
            if (appointment is null) return NotFound();

            if (!IsPrescriptionEligible(appointment.Status))
            {
                TempData["Error"] = GetIneligibleAppointmentMessage(appointment.Status);
                return RedirectToPatientOrAppointment(appointment);
            }

            var existing = await prescriptionService.GetByAppointmentIdAsync(appointmentId, cancellationToken);
            if (existing is not null) return RedirectToAction(nameof(ByAppointment), new { appointmentId });

            var patientName = User.Identity?.Name;
            if (User.IsInRole("Doctor"))
            {
                var patients = await patientService.GetMyPatientsAsync(cancellationToken);
                patientName = patients.FirstOrDefault(x =>
                    string.Equals(x.AppUserId, appointment.PatientId, StringComparison.Ordinal))?.FullName;
                if (string.IsNullOrWhiteSpace(patientName))
                    return Forbid();
            }

            return View(new CreatePrescriptionViewModel
            {
                AppointmentId = appointmentId,
                Appointment = appointment,
                PatientName = patientName,
                PrescriptionItems = [new()]
            });
        }
        catch (UnauthorizedAccessException exception)
        {
            return exception.Message == "403" ? Forbid() : Challenge();
        }
        catch (HttpRequestException exception) when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            return NotFound();
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Reçete formu hazırlanamadı: {AppointmentId}", appointmentId);
            TempData["Error"] = "Randevu veya reçete servisine ulaşılamıyor.";
            return RedirectToAction("Details", "Appointment", new { id = appointmentId });
        }
    }

    [HttpPost("Create")]
    [HttpPost("Create/{appointmentId:int}")]
    [Authorize(Roles = "Admin,Doctor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [FromRoute] int? appointmentId,
        [FromForm] CreatePrescriptionViewModel model,
        CancellationToken cancellationToken)
    {
        // The form can be posted to either /Prescription/Create or
        // /Prescription/Create/{appointmentId}. Reject conflicting route/form IDs.
        if (appointmentId.HasValue)
        {
            if (model.AppointmentId > 0 && model.AppointmentId != appointmentId.Value)
                return BadRequest("Randevu numarası form ve URL arasında uyuşmuyor.");

            model.AppointmentId = appointmentId.Value;
        }

        if (model.AppointmentId <= 0)
            ModelState.AddModelError(nameof(model.AppointmentId), "Geçerli bir randevu seçilmelidir.");

        if (model.PrescriptionItems is null || model.PrescriptionItems.Count == 0)
        {
            ModelState.AddModelError(nameof(model.PrescriptionItems), "En az bir ilaç eklemelisin.");
            model.PrescriptionItems = [new()];
        }
        else if (model.PrescriptionItems.Count > 50)
            ModelState.AddModelError(nameof(model.PrescriptionItems), "Bir reçeteye en fazla 50 ilaç eklenebilir.");

        if (!ModelState.IsValid) return await ReturnCreateViewAsync(model, cancellationToken);

        try
        {
            // Re-fetch the appointment immediately before creating the prescription.
            // Prescription API performs the final ownership check and derives IDs itself.
            var appointment = await appointmentService.GetByIdAsync(model.AppointmentId, cancellationToken);
            if (appointment is null) return NotFound();

            if (!IsPrescriptionEligible(appointment.Status))
            {
                TempData["Error"] = GetIneligibleAppointmentMessage(appointment.Status);
                return RedirectToPatientOrAppointment(appointment);
            }

            var existing = await prescriptionService.GetByAppointmentIdAsync(model.AppointmentId, cancellationToken);
            if (existing is not null)
            {
                TempData["Error"] = "Bu randevu için zaten reçete oluşturulmuş.";
                return RedirectToAction(nameof(ByAppointment), new { appointmentId = model.AppointmentId });
            }

            await prescriptionService.CreateAsync(new CreatePrescriptionDto
            {
                AppointmentId = model.AppointmentId,
                PrescriptionItems = model.PrescriptionItems
            }, cancellationToken);

            TempData["Success"] = "Reçete başarıyla oluşturuldu.";
            return RedirectToAction(nameof(ByAppointment), new { appointmentId = model.AppointmentId });
        }
        catch (UnauthorizedAccessException exception)
        {
            return exception.Message == "403" ? Forbid() : Challenge();
        }
        catch (HttpRequestException exception) when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            return NotFound();
        }
        catch (Exception exception) when (exception is HttpRequestException or InvalidDataException)
        {
            logger.LogWarning(exception, "Reçete oluşturulamadı: {AppointmentId}", model.AppointmentId);
            ModelState.AddModelError(string.Empty, GetSafeErrorMessage(exception));
            return await ReturnCreateViewAsync(model, cancellationToken);
        }
    }

    private async Task<List<ResultPrescriptionDto>> GetDoctorPrescriptionsAsync(
        IReadOnlyCollection<DoctorPatientDto> patients,
        CancellationToken cancellationToken)
    {
        // Prefer the dedicated doctor-scoped endpoint.
        try
        {
            var doctorPrescriptions = await prescriptionService.GetMineAsync(cancellationToken);
            if (doctorPrescriptions.Count > 0)
                return doctorPrescriptions;

            logger.LogWarning(
                "PrescriptionService /mine returned an empty list. Falling back to the existing patient-scoped endpoint for {PatientCount} doctor patients.",
                patients.Count);
        }
        catch (HttpRequestException exception) when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            logger.LogWarning(
                exception,
                "PrescriptionService /mine endpoint returned 404. Falling back to patient-scoped prescription queries.");
        }

        // ByPatientId is already used by DoctorPatientsController.Details. The API filters
        // the result to the authenticated doctor's DoctorId, so a client cannot read another
        // doctor's prescriptions merely by changing the patient ID.
        var prescriptions = new List<ResultPrescriptionDto>();
        var patientIds = patients
            .Where(patient => !string.IsNullOrWhiteSpace(patient.AppUserId))
            .Select(patient => patient.AppUserId)
            .Distinct(StringComparer.OrdinalIgnoreCase);

        foreach (var patientId in patientIds)
        {
            var patientPrescriptions = await prescriptionService.GetByPatientIdAsync(
                patientId,
                cancellationToken);
            prescriptions.AddRange(patientPrescriptions);
        }

        return prescriptions
            .GroupBy(prescription => prescription.PrescriptionId)
            .Select(group => group.First())
            .OrderByDescending(prescription => prescription.CreatedDate)
            .ToList();
    }

    private async Task<IActionResult> ReturnCreateViewAsync(CreatePrescriptionViewModel model, CancellationToken cancellationToken)
    {
        try
        {
            model.Appointment = await appointmentService.GetByIdAsync(model.AppointmentId, cancellationToken);
            if (model.Appointment is null) return NotFound();
            if (!IsPrescriptionEligible(model.Appointment.Status))
            {
                TempData["Error"] = GetIneligibleAppointmentMessage(model.Appointment.Status);
                return RedirectToPatientOrAppointment(model.Appointment);
            }
            if (User.IsInRole("Doctor"))
            {
                var patients = await patientService.GetMyPatientsAsync(cancellationToken);
                model.PatientName = patients.FirstOrDefault(x =>
                    string.Equals(x.AppUserId, model.Appointment.PatientId, StringComparison.Ordinal))?.FullName;
                if (string.IsNullOrWhiteSpace(model.PatientName)) return Forbid();
            }
        }
        catch (UnauthorizedAccessException exception)
        {
            return exception.Message == "403" ? Forbid() : Challenge();
        }
        catch (HttpRequestException)
        {
            return NotFound();
        }

        return View("Create", model);
    }

    private IActionResult RedirectToPatientOrAppointment(Doccure.WebUI.Dtos.AppointmentDtos.GetAppointmentByIdDto appointment)
    {
        if (User.IsInRole("Doctor") && !string.IsNullOrWhiteSpace(appointment.PatientId))
        {
            return RedirectToAction("Details", "DoctorPatients", new { appUserId = appointment.PatientId });
        }

        return RedirectToAction("Index", "Appointment");
    }

    private static bool IsPrescriptionEligible(string? status) =>
        string.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase);

    private static string GetIneligibleAppointmentMessage(string? status) =>
        string.Equals(status, "Pending", StringComparison.OrdinalIgnoreCase)
            ? "Randevu henüz onaylanmadı. Reçete, randevu onaylandıktan sonra oluşturulabilir."
            : string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase)
                ? "İptal edilmiş bir randevu için reçete oluşturulamaz."
                : "Bu randevu durumu için reçete oluşturulamaz.";

    private string? GetCurrentUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");

    private static string GetSafeErrorMessage(Exception exception)
    {
        if (exception is UnauthorizedAccessException unauthorized)
            return unauthorized.Message == "403"
                ? "Bu reçete için yetkin bulunmuyor."
                : "Oturumun geçersiz veya süresi dolmuş. Yeniden giriş yap.";

        if (exception is HttpRequestException requestException && requestException.StatusCode == HttpStatusCode.NotFound)
            return "İstenen randevu veya reçete bulunamadı.";

        if (exception is HttpRequestException conflictException && conflictException.StatusCode == HttpStatusCode.Conflict)
            return "Reçete yalnızca onaylanmış bir randevu için oluşturulabilir.";

        return "İşlem tamamlanamadı. API Gateway ve PrescriptionService durumunu kontrol et.";
    }
}
