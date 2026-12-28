using Doccure.WebUI.Services.AppointmentServices;
using Doccure.WebUI.Services.DoctorServices;
using Doccure.WebUI.Services.OrderServices;
using Doccure.WebUI.Services.PatientServices;
using Doccure.WebUI.Services.QueueServices;
using Doccure.WebUI.ViewModels.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class HomeController(
    IAppointmentService appointmentService,
    IPatientService patientService,
    IDoctorService doctorService,
    IOrderService orderService,
    IQueueService queueService,
    ILogger<HomeController> logger) : Controller
{
    private bool _hasDataWarnings;

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var appointmentsTask = LoadAsync("appointments", () => appointmentService.GetAllAsync(cancellationToken), new List<Doccure.WebUI.Dtos.AppointmentDtos.ResultAppointmentDto>());
        var patientsTask = LoadAsync("patients", () => patientService.GetAllPatientsAsync(cancellationToken), new List<Doccure.WebUI.Dtos.PatientServices.ResultPatientDto>());
        var doctorsTask = LoadAsync("doctors", () => doctorService.GetAllDoctorsAsync(), new List<Doccure.WebUI.Dtos.DoctorDtos.ResultDoctorDto>());
        var ordersTask = LoadAsync("orders", () => orderService.GetAllOrdersAsync(cancellationToken), new List<Doccure.WebUI.Dtos.OrderDtos.ResultOrderDto>());
        var queueTask = LoadAsync("queues", () => queueService.GetAllAsync(cancellationToken), new List<Doccure.WebUI.Dtos.QueueDtos.ResultPatientQueueDto>());

        await Task.WhenAll(appointmentsTask, patientsTask, doctorsTask, ordersTask, queueTask);
        var appointments = appointmentsTask.Result;
        var patients = patientsTask.Result;
        var doctors = doctorsTask.Result;
        var orders = ordersTask.Result;
        var queues = queueTask.Result;
        var doctorNames = doctors
            .Where(x => !string.IsNullOrWhiteSpace(x.DoctorId))
            .GroupBy(x => x.DoctorId.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => $"{x.First().Name} {x.First().Surname}".Trim(), StringComparer.OrdinalIgnoreCase);
        var today = DateTime.Today;
        var now = DateTime.Now;

        var model = new DashboardViewModel
        {
            IsAdmin = true,
            RoleLabel = "Yönetici",
            Heading = "Yönetim Paneli",
            Greeting = $"Hoş geldin, {User.Identity?.Name ?? "Yönetici"}",
            HasDataWarnings = _hasDataWarnings,
            DataWarningMessage = _hasDataWarnings ? "Bazı servislerden veri alınamadı. Erişilebilen bilgiler gösteriliyor; servis durumlarını kontrol et." : null,
            AppointmentCount = appointments.Count,
            TodayAppointmentCount = appointments.Count(x => x.AppointmentDate.Date == today),
            UpcomingAppointmentCount = appointments.Count(x => x.AppointmentDate >= now && !IsCancelled(x.Status)),
            PendingAppointmentCount = appointments.Count(x => string.Equals(x.Status, "Pending", StringComparison.OrdinalIgnoreCase)),
            PatientCount = patients.Count,
            DoctorCount = doctors.Count,
            OrderCount = orders.Count,
            OrderTotal = orders.Sum(x => x.TotalPrice),
            WaitingQueueCount = queues.Count(x => string.Equals(x.Status, "Waiting", StringComparison.OrdinalIgnoreCase)),
            CalledQueueCount = queues.Count(x => string.Equals(x.Status, "Called", StringComparison.OrdinalIgnoreCase)),
            Appointments = appointments.OrderByDescending(x => x.AppointmentDate).Take(7).Select(x => new DashboardAppointmentItem
            {
                AppointmentId = x.AppointmentId,
                AppointmentDate = x.AppointmentDate,
                DoctorName = doctorNames.GetValueOrDefault(x.DoctorId, "Doktor"),
                Status = x.Status,
                Price = x.Price
            }).ToList(),
            Orders = orders.OrderByDescending(x => x.OrderDate).Take(6).Select(x => new DashboardOrderItem
            {
                OrderId = x.OrderId,
                OrderDate = x.OrderDate,
                PatientName = x.PatientName ?? "Hasta",
                TotalPrice = x.TotalPrice,
                Status = x.Status ?? "Bilinmiyor"
            }).ToList()
        };

        return View(model);
    }

    private async Task<T> LoadAsync<T>(string resource, Func<Task<T>> load, T fallback)
    {
        try { return await load(); }
        catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException or InvalidDataException)
        {
            _hasDataWarnings = true;
            logger.LogWarning(exception, "Yönetim panelinde {Resource} verisi yüklenemedi.", resource);
            return fallback;
        }
    }

    private static bool IsCancelled(string? status) =>
        string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase);
}
