using Microsoft.AspNetCore.Authorization;
using Doccure.OrderService.Dtos.OrderDtos;
using Doccure.OrderService.Security;
using Doccure.OrderService.Services.OrderServices;
using Doccure.OrderService.Services.PatientIdentity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Doccure.OrderService.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public sealed class OrdersController(
    IOrderService orderService,
    ICurrentOrderPatientResolver currentPatientResolver) : ControllerBase
{
    [Authorize(Policy = "AdminOnly")]
    [HttpGet]
    public async Task<IActionResult> OrderList()
    {
        var values = await orderService.GetAllOrderAsync();
        return Ok(values);
    }

    [Authorize(Roles = "Patient")]
    [HttpGet("mine")]
    public async Task<IActionResult> MyOrders(CancellationToken cancellationToken)
    {
        var patientId = await currentPatientResolver.ResolveAsync(cancellationToken);
        var values = await orderService.GetByPatientIdAsync(patientId);
        return Ok(values);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrder(int id, CancellationToken cancellationToken)
    {
        var value = await orderService.GetByIdOrderAsync(id);
        if (value is null) return NotFound();

        if (User.IsInRole("Admin")) return Ok(value);
        if (!User.IsInRole("Patient")) return Forbid();

        var currentPatientId = await currentPatientResolver.ResolveAsync(cancellationToken);
        if (value.PatientId != currentPatientId) return Forbid();
        return Ok(value);
    }

    // Order creation is restricted to the authenticated Patient and trusted MarketService.
    [Authorize(Roles = "Patient")]
    [ServiceFilter(typeof(InternalServiceKeyAuthorizationFilter))]
    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderDto createOrderDto, CancellationToken cancellationToken)
    {
        var currentPatientId = await currentPatientResolver.ResolveAsync(HttpContext.RequestAborted);
        if (createOrderDto.PatientId != currentPatientId) return Forbid();

        var firstName = User.FindFirst("name")?.Value;
        var surname = User.FindFirst("surname")?.Value;
        var authenticatedPatientName = string.Join(" ", new[] { firstName, surname }
            .Where(value => !string.IsNullOrWhiteSpace(value)));
        if (string.IsNullOrWhiteSpace(authenticatedPatientName)) return Forbid();

        createOrderDto.PatientName = authenticatedPatientName;
        await orderService.CreateOrderAsync(createOrderDto, cancellationToken);
        return Ok(new { message = "Sipariş başarıyla oluşturuldu." });
    }
}
