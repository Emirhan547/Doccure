using Doccure.OrderService.Context;
using Doccure.OrderService.Dtos.OrderDtos;
using Doccure.OrderService.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Doccure.OrderService.Services.OrderServices;

public class OrderService(OrderContext _context) : IOrderService
{
    public async Task CreateOrderAsync(CreateOrderDto createOrderDto)
    { 
        foreach (var item in createOrderDto.OrderDetails)
        {
            item.TotalPrice = item.UnitPrice * item.Quantity;
        }

        createOrderDto.TotalPrice = createOrderDto.OrderDetails.Sum(x => x.TotalPrice);

        var value = createOrderDto.Adapt<Order>();

        value.OrderDate = DateTime.Now;
        value.Status = "Waiting";

        await _context.Orders.AddAsync(value);
        await _context.SaveChangesAsync();
    }
    public async Task<List<ResultOrderDto>> GetAllOrderAsync()
    {
        var values = await _context.Orders.ToListAsync();
        return values.Adapt<List<ResultOrderDto>>();
    }
    public async Task<GetByIdOrderDto> GetByIdOrderAsync(int id)
    {
        var value = await _context.Orders.Include(x => x.OrderDetails).FirstOrDefaultAsync(x => x.OrderId == id);
        return value.Adapt<GetByIdOrderDto>();
    }
}
