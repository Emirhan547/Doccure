using Doccure.WebUI.Dtos.BranchDtos;
using Doccure.WebUI.Dtos.PatientServices;
using Doccure.WebUI.Dtos.QueueDtos;
using Doccure.WebUI.Services.BranchServices;
using Doccure.WebUI.Services.PatientServices;
using Doccure.WebUI.Services.QueueServices;
using Doccure.WebUI.ViewModels.Queue;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Doctor")]
public sealed class QueueController(
    IQueueService queueService,
    IBranchService branchService,
    IPatientService patientService,
    IConfiguration configuration,
    ILogger<QueueController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var warnings = new List<string>();
        List<ResultPatientQueueDto> items = [];
        ResultPatientQueueDto? current = null;
        List<ResultBranchDto> branches = [];
        List<ResultPatientDto> patients = [];

        try { items = await queueService.GetAllAsync(cancellationToken); }
        catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException)
        {
            logger.LogWarning(exception, "Queue listesi yüklenemedi.");
            warnings.Add("Sıra listesi yüklenemedi.");
        }

        try { current = await queueService.GetCurrentAsync(cancellationToken); }
        catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException)
        {
            logger.LogWarning(exception, "Çağrılan hasta bilgisi yüklenemedi.");
            warnings.Add("Şu an çağrılan hasta bilgisi alınamadı.");
        }

        if (User.IsInRole("Admin"))
        {
            try { branches = await branchService.GetAllBranchesAsync(); }
            catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException)
            {
                logger.LogWarning(exception, "Queue ekranı için branş listesi yüklenemedi.");
                warnings.Add("Branş listesi yüklenemedi.");
            }

            try { patients = await patientService.GetAllPatientsAsync(cancellationToken); }
            catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException)
            {
                logger.LogWarning(exception, "Queue ekranı için hasta listesi yüklenemedi.");
                warnings.Add("Hasta listesi alınamadı; hasta kimliğini elle girmek yerine önce hasta servisini kontrol et.");
            }
        }

        var gatewayBaseUrl = configuration["ApiGateway:BaseUrl"]
            ?? throw new InvalidOperationException("ApiGateway:BaseUrl ayarlanmamış.");
        var hubUrl = new Uri(new Uri(gatewayBaseUrl, UriKind.Absolute), "queueHub").ToString();

        return View(new QueueDashboardViewModel
        {
            Items = items.OrderBy(x => x.QueueNumber).ToList(),
            Branches = branches,
            Patients = patients,
            CurrentPatient = current,
            HubUrl = hubUrl,
            HubTokenUrl = Url.Content("~/Notifications/HubAccessToken") ?? "/Notifications/HubAccessToken",
            DataWarningMessage = warnings.Count > 0 ? string.Join(" ", warnings) : null
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePatientQueueRequest request, CancellationToken cancellationToken)
    {
        if (User.IsInRole("Admin") && string.IsNullOrWhiteSpace(request.BranchId))
            ModelState.AddModelError(nameof(request.BranchId), "Admin kullanıcısı için branş seçimi zorunludur.");

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Hasta adı, sıra numarası ve branş bilgilerini kontrol et.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await queueService.CreateAsync(request, cancellationToken);
            TempData["Success"] = "Hasta sıraya eklendi.";
        }
        catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException)
        {
            logger.LogWarning(exception, "Hasta kuyruğa eklenemedi.");
            TempData["Error"] = GetSafeErrorMessage(exception);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Call(int id, CancellationToken cancellationToken)
    {
        try
        {
            await queueService.CallPatientAsync(id, cancellationToken);
            TempData["Success"] = "Hasta çağrıldı. Açık Queue ekranları SignalR üzerinden güncellenir.";
        }
        catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException)
        {
            logger.LogWarning(exception, "Hasta çağrılamadı: {QueueId}", id);
            TempData["Error"] = GetSafeErrorMessage(exception);
        }

        return RedirectToAction(nameof(Index));
    }

    private static string GetSafeErrorMessage(Exception exception)
    {
        if (exception is UnauthorizedAccessException unauthorized)
            return unauthorized.Message == "403"
                ? "Bu işlem için yetkin bulunmuyor."
                : "Oturumun geçersiz veya süresi dolmuş. Yeniden giriş yap.";

        return "Queue servisine erişilemedi. API Gateway ve QueueService durumunu kontrol et.";
    }
}
