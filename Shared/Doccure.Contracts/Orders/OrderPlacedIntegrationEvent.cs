using Doccure.Contracts.IntegrationEvents;

namespace Doccure.Contracts.Orders;

public sealed record OrderPlacedIntegrationEvent(
    Guid EventId,
    DateTime OccurredOnUtc,
    int OrderId,
    int PatientId,
    DateTime OrderDate,
    decimal TotalPrice,
    long CartVersion) : IIntegrationEvent;
