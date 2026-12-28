using System.Text.Json;
using Doccure.Contracts.Orders;
using Doccure.OrderService.Context;
using Doccure.OrderService.Dtos.OrderDtos;
using Doccure.OrderService.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Doccure.OrderService.Services.OrderServices;

public class OrderService(OrderContext context) : IOrderService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task CreateOrderAsync(
        CreateOrderDto createOrderDto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(createOrderDto);
        if (createOrderDto.OrderDetails is null || createOrderDto.OrderDetails.Count == 0)
        {
            throw new ArgumentException("At least one order detail is required.", nameof(createOrderDto));
        }

        if (createOrderDto.OrderDetails.Any(item => item.Quantity is < 1 or > 100 || item.UnitPrice < 0))
        {
            throw new ArgumentException("Order details contain an invalid quantity or unit price.", nameof(createOrderDto));
        }

        foreach (var item in createOrderDto.OrderDetails)
        {
            item.TotalPrice = item.UnitPrice * item.Quantity;
        }

        createOrderDto.TotalPrice = createOrderDto.OrderDetails.Sum(item => item.TotalPrice);
        var order = createOrderDto.Adapt<Order>();
        order.OrderDate = DateTime.UtcNow;
        order.Status = "Waiting";

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await context.Orders.AddAsync(order, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            var integrationEvent = new OrderPlacedIntegrationEvent(
                EventId: Guid.NewGuid(),
                OccurredOnUtc: DateTime.UtcNow,
                OrderId: order.OrderId,
                PatientId: order.PatientId,
                OrderDate: order.OrderDate,
                TotalPrice: order.TotalPrice,
                CartVersion: createOrderDto.CartVersion);

            var outboxMessage = new OrderOutboxMessage
            {
                Id = integrationEvent.EventId,
                EventType = typeof(OrderPlacedIntegrationEvent).FullName ?? nameof(OrderPlacedIntegrationEvent),
                Payload = JsonSerializer.Serialize(integrationEvent, JsonOptions),
                OccurredOnUtc = integrationEvent.OccurredOnUtc,
                NextAttemptOnUtc = integrationEvent.OccurredOnUtc
            };

            await context.OutboxMessages.AddAsync(outboxMessage, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task<List<ResultOrderDto>> GetAllOrderAsync()
    {
        var values = await context.Orders.AsNoTracking().ToListAsync();
        return values.Adapt<List<ResultOrderDto>>();
    }

    public async Task<List<ResultOrderDto>> GetByPatientIdAsync(int patientId)
    {
        var values = await context.Orders
            .AsNoTracking()
            .Where(order => order.PatientId == patientId)
            .OrderByDescending(order => order.OrderDate)
            .ToListAsync();
        return values.Adapt<List<ResultOrderDto>>();
    }

    public async Task<GetByIdOrderDto?> GetByIdOrderAsync(int id)
    {
        var value = await context.Orders
            .AsNoTracking()
            .Include(order => order.OrderDetails)
            .FirstOrDefaultAsync(order => order.OrderId == id);
        return value?.Adapt<GetByIdOrderDto>();
    }
}
