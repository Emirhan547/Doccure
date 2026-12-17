using Doccure.Appointment.Application.Abstractions.Messaging;
using Doccure.Contracts.IntegrationEvents;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Doccure.Appointment.Infrastructure.Persistence
{
    public sealed class OutboxWriter(AppointmentDbContext context) : IOutboxWriter
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        public async Task AddAsync<TEvent>(
            TEvent integrationEvent,
            CancellationToken cancellationToken = default)
            where TEvent : IIntegrationEvent
        {
            ArgumentNullException.ThrowIfNull(integrationEvent);

            var outboxMessage = new OutboxMessage
            {
                Id = integrationEvent.EventId,
                EventType = typeof(TEvent).FullName ?? typeof(TEvent).Name,
                Payload = JsonSerializer.Serialize(integrationEvent, JsonOptions),
                OccurredOnUtc = integrationEvent.OccurredOnUtc,
                NextAttemptOnUtc = integrationEvent.OccurredOnUtc
            };

            await context.OutboxMessages.AddAsync(outboxMessage, cancellationToken);
        }
    }
}
