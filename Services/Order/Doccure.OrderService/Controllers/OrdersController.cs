using Microsoft.AspNetCore.Authorization;
using Doccure.OrderService.Dtos.OrderDtos;
using Doccure.OrderService.Services.OrderServices;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.OrderService.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class OrdersController(IOrderService _orderService) : ControllerBase
{
    [Authorize(Policy = "AdminOrDoctor")]
    [HttpGet]
    public async Task<IActionResult> OrderList()
    {
        var values = await _orderService.GetAllOrderAsync();
        return Ok(values);
    }

    [Authorize(Policy = "AdminOrDoctor")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(int id)
    {
        var value = await _orderService.GetByIdOrderAsync(id);
        return Ok(value);
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderDto createOrderDto)
    {
        await _orderService.CreateOrderAsync(createOrderDto);
        return Ok("Sipariş başarıyla oluşturuldu");
    }
}
