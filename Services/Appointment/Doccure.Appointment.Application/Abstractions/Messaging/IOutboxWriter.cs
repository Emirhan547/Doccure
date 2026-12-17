using Doccure.Contracts.IntegrationEvents;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doccure.Appointment.Application.Abstractions.Messaging;
public interface IOutboxWriter
{
    Task AddAsync<TEvent>(
        TEvent integrationEvent,
        CancellationToken cancellationToken = default)
        where TEvent : IIntegrationEvent;
}

