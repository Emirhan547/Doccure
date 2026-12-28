using Doccure.Contracts.Orders;
using Doccure.MarketService.Services.CartServices;
using MassTransit;

namespace Doccure.MarketService.Consumers;

/// <summary>Clears the patient's Redis cart only after OrderService has committed the order.</summary>
public sealed class OrderPlacedIntegrationEventConsumer(
    ICartService cartService,
    ILogger<OrderPlacedIntegrationEventConsumer> logger)
    : IConsumer<OrderPlacedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<OrderPlacedIntegrationEvent> context)
    {
        var message = context.Message;
        var cleared = await cartService.ClearCartIfVersionMatchesAsync(
            message.PatientId,
            message.CartVersion);

        logger.LogInformation(
            "OrderPlaced event {EventId} processed for patient {PatientId} and order {OrderId}. CartCleared={CartCleared}",
            message.EventId,
            message.PatientId,
            message.OrderId,
            cleared);
    }
}
