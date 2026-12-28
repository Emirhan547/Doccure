using System.Security.Claims;
using Doccure.WebUI.Services.AppointmentServices;
using Doccure.WebUI.Services.CartServices;
using Doccure.WebUI.Services.DoctorServices;
using Doccure.WebUI.Services.OrderServices;
using Doccure.WebUI.Services.PrescriptionServices;
using Doccure.WebUI.Services.QueueServices;
using Doccure.WebUI.ViewModels.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Controllers;

[Authorize(Roles = "Doctor,Patient")]
[Route("Dashboard")]
public sealed class DashboardController(
    IAppointmentService appointmentService,
    IDoctorService doctorService,
    IQueueService queueService,
    IOrderService orderService,
    ICartService cartService,
    IPrescriptionService prescriptionService,
    ILogger<DashboardController> logger) : Controller
{
    private bool _hasDataWarnings;

    [HttpGet("")]
    [HttpGet("Index")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        if (User.IsInRole("Doctor")) return await BuildDoctorDashboardAsync(cancellationToken);
        if (User.IsInRole("Patient")) return await BuildPatientDashboardAsync(cancellationToken);
        return Forbid();
    }

    private async Task<IActionResult> BuildDoctorDashboardAsync(CancellationToken cancellationToken)
    {
        var appointmentsTask = LoadAsync("appointments", () => appointmentService.GetMineAsync(cancellationToken), new List<Doccure.WebUI.Dtos.AppointmentDtos.ResultAppointmentDto>());
        var queuesTask = LoadAsync("queues", () => queueService.GetAllAsync(cancellationToken), new List<Doccure.WebUI.Dtos.QueueDtos.ResultPatientQueueDto>());
        var currentTask = LoadAsync<Doccure.WebUI.Dtos.QueueDtos.ResultPatientQueueDto?>("current queue", () => queueService.GetCurrentAsync(cancellationToken), null);
        var doctorsTask = LoadAsync("doctor names", () => doctorService.GetAllDoctorsAsync(), new List<Doccure.WebUI.Dtos.DoctorDtos.ResultDoctorDto>());
        await Task.WhenAll(appointmentsTask, queuesTask, currentTask, doctorsTask);

        var appointments = appointmentsTask.Result;
        var queues = queuesTask.Result;
        var current = currentTask.Result;
        var doctorNames = doctorsTask.Result
            .Where(x => !string.IsNullOrWhiteSpace(x.DoctorId))
            .GroupBy(x => x.DoctorId.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => $"{x.First().Name} {x.First().Surname}".Trim(), StringComparer.OrdinalIgnoreCase);
        var now = DateTime.Now;
        var today = DateTime.Today;

        return View("Index", new DashboardViewModel
        {
            IsDoctor = true,
            RoleLabel = "Doktor",
            Heading = "Doktor Paneli",
            Greeting = $"Hoş geldin, {User.Identity?.Name ?? "Doktor"}",
            HasDataWarnings = _hasDataWarnings,
            DataWarningMessage = _hasDataWarnings ? "Bazı servislerden veri alınamadı. Görünen bilgiler erişilebilen servislerden yüklenmiştir." : null,
            AppointmentCount = appointments.Count,
            TodayAppointmentCount = appointments.Count(x => x.AppointmentDate.Date == today),
            UpcomingAppointmentCount = appointments.Count(x => x.AppointmentDate >= now && !IsCancelled(x.Status)),
            PendingAppointmentCount = appointments.Count(x => string.Equals(x.Status, "Pending", StringComparison.OrdinalIgnoreCase)),
            WaitingQueueCount = queues.Count(x => string.Equals(x.Status, "Waiting", StringComparison.OrdinalIgnoreCase)),
            CalledQueueCount = queues.Count(x => string.Equals(x.Status, "Called", StringComparison.OrdinalIgnoreCase)),
            CurrentPatientName = current?.PatientName,
            CurrentQueueNumber = current?.QueueNumber,
            Appointments = appointments.OrderByDescending(x => x.AppointmentDate).Take(7).Select(x => new DashboardAppointmentItem
            {
                AppointmentId = x.AppointmentId,
                AppointmentDate = x.AppointmentDate,
                DoctorName = doctorNames.GetValueOrDefault(x.DoctorId, "Size ait randevu"),
                Status = x.Status,
                Price = x.Price
            }).ToList()
        });
    }

    private async Task<IActionResult> BuildPatientDashboardAsync(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();

        var appointmentsTask = LoadAsync("appointments", () => appointmentService.GetMineAsync(cancellationToken), new List<Doccure.WebUI.Dtos.AppointmentDtos.ResultAppointmentDto>());
        var doctorsTask = LoadAsync("doctor names", () => doctorService.GetAllDoctorsAsync(), new List<Doccure.WebUI.Dtos.DoctorDtos.ResultDoctorDto>());
        var ordersTask = LoadAsync("orders", () => orderService.GetMyOrdersAsync(cancellationToken), new List<Doccure.WebUI.Dtos.OrderDtos.ResultOrderDto>());
        var cartTask = LoadAsync("cart", () => cartService.GetMyCartAsync(cancellationToken), new List<Doccure.WebUI.Dtos.CartDtos.CartItemDto>());
        var prescriptionsTask = LoadAsync("prescriptions", () => prescriptionService.GetByPatientIdAsync(userId, cancellationToken), new List<Doccure.WebUI.Dtos.PrescriptionDtos.ResultPrescriptionDto>());
        await Task.WhenAll(appointmentsTask, doctorsTask, ordersTask, cartTask, prescriptionsTask);

        var appointments = appointmentsTask.Result;
        var doctors = doctorsTask.Result;
        var orders = ordersTask.Result;
        var cart = cartTask.Result;
        var prescriptions = prescriptionsTask.Result;
        var doctorNames = doctors
            .Where(x => !string.IsNullOrWhiteSpace(x.DoctorId))
            .GroupBy(x => x.DoctorId.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => $"{x.First().Name} {x.First().Surname}".Trim(), StringComparer.OrdinalIgnoreCase);
        var now = DateTime.Now;
        var today = DateTime.Today;

        return View("PatientIndex", new DashboardViewModel
        {
            IsPatient = true,
            RoleLabel = "Hasta",
            Heading = "Hasta Paneli",
            Greeting = $"Hoş geldin, {User.Identity?.Name ?? "Hasta"}",
            HasDataWarnings = _hasDataWarnings,
            DataWarningMessage = _hasDataWarnings ? "Bazı bilgiler yüklenemedi. Hasta profilinin ve ilgili servislerin hazır olduğunu kontrol et." : null,
            AppointmentCount = appointments.Count,
            TodayAppointmentCount = appointments.Count(x => x.AppointmentDate.Date == today),
            UpcomingAppointmentCount = appointments.Count(x => x.AppointmentDate >= now && !IsCancelled(x.Status)),
            PendingAppointmentCount = appointments.Count(x => string.Equals(x.Status, "Pending", StringComparison.OrdinalIgnoreCase)),
            OrderCount = orders.Count,
            OrderTotal = orders.Sum(x => x.TotalPrice),
            PrescriptionCount = prescriptions.Count,
            CartItemCount = cart.Sum(x => x.Quantity),
            CartTotal = cart.Sum(x => x.Price * x.Quantity),
            Appointments = appointments
                .OrderBy(x => IsCancelled(x.Status) ? 2 : x.AppointmentDate >= now ? 0 : 1)
                .ThenBy(x => !IsCancelled(x.Status) && x.AppointmentDate >= now ? x.AppointmentDate : DateTime.MaxValue)
                .ThenByDescending(x => x.AppointmentDate)
                .Take(6)
                .Select(x => new DashboardAppointmentItem
                {
                    AppointmentId = x.AppointmentId,
                    AppointmentDate = x.AppointmentDate,
                    DoctorName = doctorNames.GetValueOrDefault(x.DoctorId, "Doktor"),
                    Status = x.Status,
                    Price = x.Price
                }).ToList(),
            Orders = orders.OrderByDescending(x => x.OrderDate).Take(5).Select(x => new DashboardOrderItem
            {
                OrderId = x.OrderId,
                OrderDate = x.OrderDate,
                PatientName = "Siparişim",
                TotalPrice = x.TotalPrice,
                Status = x.Status ?? "Bilinmiyor"
            }).ToList(),
            Prescriptions = prescriptions.OrderByDescending(x => x.CreatedDate).Take(5).Select(x => new DashboardPrescriptionItem
            {
                PrescriptionId = x.PrescriptionId,
                AppointmentId = x.AppointmentId,
                CreatedDate = x.CreatedDate,
                MedicineCount = x.PrescriptionItems?.Count ?? 0
            }).ToList()
        });
    }

    private async Task<T> LoadAsync<T>(string resource, Func<Task<T>> load, T fallback)
    {
        try { return await load(); }
        catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException or InvalidDataException)
        {
            _hasDataWarnings = true;
            logger.LogWarning(exception, "{Role} panelinde {Resource} verisi yüklenemedi.", User.IsInRole("Doctor") ? "Doctor" : "Patient", resource);
            return fallback;
        }
    }

    private static bool IsCancelled(string? status) =>
        string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase);
}
