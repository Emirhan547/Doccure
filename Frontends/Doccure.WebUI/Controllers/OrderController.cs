using Doccure.WebUI.Services.OrderServices;
using Doccure.WebUI.Services.PatientServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Controllers;

[Authorize]
public sealed class OrderController(
    IOrderService orderService,
    IPatientService patientService,
    ILogger<OrderController> logger) : Controller
{
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> OrderList(CancellationToken cancellationToken)
    {
        try
        {
            ViewBag.OrderTitle = "Sipariş Yönetimi";
            return View("OrderList", await orderService.GetAllOrdersAsync(cancellationToken));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Admin order list could not be loaded.");
            ViewBag.ApiError = GetUserMessage(exception);
            return View("OrderList", new List<Doccure.WebUI.Dtos.OrderDtos.ResultOrderDto>());
        }
    }

    [Authorize(Roles = "Patient")]
    [HttpGet]
    public async Task<IActionResult> MyOrders(CancellationToken cancellationToken)
    {
        try
        {
            _ = await patientService.GetMyMarketPatientIdAsync(cancellationToken);
            ViewBag.OrderTitle = "Siparişlerim";
            return View("OrderList", await orderService.GetMyOrdersAsync(cancellationToken));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Current patient order list could not be loaded.");
            ViewBag.ApiError = GetUserMessage(exception);
            return View("OrderList", new List<Doccure.WebUI.Dtos.OrderDtos.ResultOrderDto>());
        }
    }

    [Authorize(Roles = "Admin,Patient")]
    [HttpGet]
    public async Task<IActionResult> OrderDetail(int id, CancellationToken cancellationToken)
    {
        if (id <= 0) return BadRequest();

        try
        {
            if (User.IsInRole("Patient"))
            {
                _ = await patientService.GetMyMarketPatientIdAsync(cancellationToken);
            }

            var value = await orderService.GetByIdOrderAsync(id, cancellationToken);
            return View(value);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Order detail could not be loaded. OrderId: {OrderId}", id);
            if (exception is UnauthorizedAccessException && exception.Message == "403")
                return Forbid();
            TempData["ErrorMessage"] = GetUserMessage(exception);
            return User.IsInRole("Admin")
                ? RedirectToAction(nameof(OrderList))
                : RedirectToAction(nameof(MyOrders));
        }
    }

    private static string GetUserMessage(Exception exception) => exception switch
    {
        UnauthorizedAccessException when exception.Message == "401" => "Oturumunuz sona erdi. Yeniden giriş yapın.",
        UnauthorizedAccessException when exception.Message == "403" => "Bu siparişe erişim yetkiniz bulunmuyor.",
        InvalidDataException => "Hasta profiliniz bulunamadı. Hasta profiliniz oluşturulduktan sonra siparişlerinizi görüntüleyebilirsiniz.",
        KeyNotFoundException => "Hasta profiliniz veya istenen sipariş bulunamadı.",
        HttpRequestException httpException
     when httpException.StatusCode == System.Net.HttpStatusCode.NotFound
     => "İstenen sipariş veya hasta profili bulunamadı.",
        HttpRequestException => "Sipariş servisine şu anda ulaşılamıyor.",
        _ => "Sipariş bilgileri alınırken bir hata oluştu."
    };
}
