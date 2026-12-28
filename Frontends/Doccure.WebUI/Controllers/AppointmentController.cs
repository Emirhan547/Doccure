using System.Net;
using Doccure.WebUI.Dtos.AppointmentDtos;
using Doccure.WebUI.Services.AppointmentServices;
using Doccure.WebUI.Services.DoctorServices;
using Doccure.WebUI.Services.PatientServices;
using Doccure.WebUI.ViewModels.Appointments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Controllers;

[Authorize]
[Route("Appointment")]
public sealed class AppointmentController(
    IAppointmentService appointmentService,
    IDoctorService doctorService,
    IPatientService patientService,
    ILogger<AppointmentController> logger) : Controller
{
    [HttpGet("")]
    [HttpGet("Index")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            List<ResultAppointmentDto> appointments;
            if (User.IsInRole("Admin"))
                appointments = await appointmentService.GetAllAsync(cancellationToken);
            else if (User.IsInRole("Doctor") || User.IsInRole("Patient"))
                appointments = await appointmentService.GetMineAsync(cancellationToken);
            else
                return Forbid();

            var doctorNames = new Dictionary<string, string>(StringComparer.Ordinal);
            string? dataWarning = null;
            try
            {
                var doctors = await doctorService.GetAllDoctorsAsync();
                doctorNames = doctors
                    .Where(x => !string.IsNullOrWhiteSpace(x.DoctorId))
                    .GroupBy(x => x.DoctorId.Trim(), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(x => x.Key, x => $"{x.First().Name} {x.First().Surname}".Trim(), StringComparer.OrdinalIgnoreCase);
            }
            catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException)
            {
                logger.LogWarning(exception, "Randevu ekranında doktor adları yüklenemedi.");
                dataWarning = "Doktor adları şu anda yüklenemedi; randevu kayıtları yine de görüntüleniyor.";
            }

            return View(new AppointmentIndexViewModel
            {
                Appointments = appointments.OrderByDescending(x => x.AppointmentDate).ToList(),
                DoctorNames = doctorNames,
                DataWarningMessage = dataWarning,
                CanCreate = User.IsInRole("Admin") || User.IsInRole("Patient"),
                CanManage = User.IsInRole("Admin") || User.IsInRole("Doctor"),
                Heading = User.IsInRole("Admin") ? "Tüm Randevular" : "Randevularım"
            });
        }
        catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException)
        {
            logger.LogWarning(exception, "Randevu listesi yüklenemedi.");
            TempData["Error"] = GetSafeErrorMessage(exception);
            return View(new AppointmentIndexViewModel
            {
                CanCreate = User.IsInRole("Admin") || User.IsInRole("Patient"),
                CanManage = User.IsInRole("Admin") || User.IsInRole("Doctor"),
                Heading = User.IsInRole("Admin") ? "Tüm Randevular" : "Randevularım"
            });
        }
    }

    [HttpGet("Create")]
    [Authorize(Roles = "Admin,Patient")]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        if (User.IsInRole("Patient"))
            await patientService.EnsureMyProfileAsync(cancellationToken);

        var model = await BuildCreateModelAsync(cancellationToken);
        return View(model);
    }

    [HttpPost("Create")]
    [Authorize(Roles = "Admin,Patient")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateAppointmentViewModel model,
        CancellationToken cancellationToken)
    {
        if (model.AppointmentDate <= DateTime.Now)
            ModelState.AddModelError(nameof(model.AppointmentDate), "Randevu tarihi ileri bir zaman olmalıdır.");

        if (User.IsInRole("Admin") && string.IsNullOrWhiteSpace(model.PatientId))
            ModelState.AddModelError(nameof(model.PatientId), "Hasta seçmelisin.");

        if (!ModelState.IsValid)
        {
            await PopulateCreateModelAsync(model, cancellationToken);
            return View(model);
        }

        try
        {
            if (User.IsInRole("Patient"))
                await patientService.EnsureMyProfileAsync(cancellationToken);

            var request = new CreateAppointmentRequest
            {
                DoctorId = model.DoctorId,
                AppointmentDate = model.AppointmentDate,
                // Patient API uses the Identity AppUserId. For Patient users the backend
                // intentionally resolves the patient from the validated JWT instead.
                PatientId = User.IsInRole("Admin") ? model.PatientId : null
            };

            var appointmentId = await appointmentService.CreateAsync(request, cancellationToken);
            TempData["Success"] = $"Randevu #{appointmentId} oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception exception) when (
            exception is HttpRequestException or UnauthorizedAccessException or InvalidDataException)
        {
            logger.LogWarning(exception, "Randevu oluşturulamadı.");
            ModelState.AddModelError(string.Empty, GetSafeErrorMessage(exception));
            await PopulateCreateModelAsync(model, cancellationToken);
            return View(model);
        }
    }

    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var appointment = await appointmentService.GetByIdAsync(id, cancellationToken);
        if (appointment is null)
            return NotFound();

        var doctorName = "Doktor bilgisi";
        try
        {
            var doctors = await doctorService.GetAllDoctorsAsync();
            var doctor = doctors.FirstOrDefault(x =>
                string.Equals(x.DoctorId?.Trim(), appointment.DoctorId?.Trim(), StringComparison.OrdinalIgnoreCase));
            if (doctor is not null)
                doctorName = $"{doctor.Name} {doctor.Surname}".Trim();
        }
        catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException)
        {
            logger.LogWarning(exception, "Randevu detayında doktor adı çözümlenemedi: {AppointmentId}", id);
        }

        return View(new AppointmentDetailsViewModel
        {
            Appointment = appointment,
            DoctorName = doctorName,
            CanManage = User.IsInRole("Admin") || User.IsInRole("Doctor"),
            ShowPatientIdentifier = User.IsInRole("Admin")
        });
    }

    [HttpPost("Update")]
    [Authorize(Roles = "Admin,Doctor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(
        UpdateAppointmentRequest request,
        CancellationToken cancellationToken)
    {
        if (request.AppointmentId <= 0 ||
            request.AppointmentDate == default ||
            !new[] { "Pending", "Approved", "Cancelled" }.Contains(request.Status, StringComparer.OrdinalIgnoreCase))
        {
            TempData["Error"] = "Randevu bilgileri geçersiz. Tarihi ve durumu kontrol et.";
            return RedirectToAction(nameof(Details), new { id = request.AppointmentId });
        }

        try
        {
            await appointmentService.UpdateAsync(request, cancellationToken);
            TempData["Success"] = "Randevu güncellendi.";
        }
        catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException)
        {
            logger.LogWarning(exception, "Randevu güncellenemedi: {AppointmentId}", request.AppointmentId);
            TempData["Error"] = GetSafeErrorMessage(exception);
        }

        return RedirectToAction(nameof(Details), new { id = request.AppointmentId });
    }

    [HttpPost("Cancel/{id:int}")]
    [Authorize(Roles = "Admin,Doctor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        try
        {
            await appointmentService.CancelAsync(id, cancellationToken);
            TempData["Success"] = "Randevu iptal edildi.";
        }
        catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException)
        {
            logger.LogWarning(exception, "Randevu iptal edilemedi: {AppointmentId}", id);
            TempData["Error"] = GetSafeErrorMessage(exception);
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<CreateAppointmentViewModel> BuildCreateModelAsync(CancellationToken cancellationToken)
    {
        var model = new CreateAppointmentViewModel { IsAdmin = User.IsInRole("Admin") };
        await PopulateCreateModelAsync(model, cancellationToken);
        return model;
    }

    private async Task PopulateCreateModelAsync(
        CreateAppointmentViewModel model,
        CancellationToken cancellationToken)
    {
        model.IsAdmin = User.IsInRole("Admin");
        model.Doctors = await doctorService.GetAllDoctorsAsync();
        model.Patients = model.IsAdmin
            ? await patientService.GetAllPatientsAsync(cancellationToken)
            : [];
    }

    private static string GetSafeErrorMessage(Exception exception)
    {
        if (exception is UnauthorizedAccessException unauthorized)
            return unauthorized.Message == "403"
                ? "Bu işlem için yetkin bulunmuyor."
                : "Oturumun geçersiz veya süresi dolmuş. Yeniden giriş yap.";

        if (exception is HttpRequestException requestException && requestException.StatusCode == HttpStatusCode.NotFound)
            return "İstenen kayıt bulunamadı.";

        return "İşlem tamamlanamadı. API Gateway ve ilgili servisin çalıştığını kontrol et.";
    }
}
