using Doccure.Contracts.IntegrationEvents;
namespace Doccure.Appointment.Application.Abstractions.Messaging;
public interface IOutboxWriter
{
    Task AddAsync<TEvent>(TEvent integrationEvent,CancellationToken cancellationToken = default)where TEvent : IIntegrationEvent;
}

