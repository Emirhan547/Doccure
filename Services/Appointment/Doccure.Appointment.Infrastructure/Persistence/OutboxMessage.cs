using System;
using System.Collections.Generic;
using System.Text;

namespace Doccure.Appointment.Infrastructure.Persistence
{
    public sealed class OutboxMessage
    {
        public Guid Id { get; set; }

        public string EventType { get; set; } = string.Empty;

        public string Payload { get; set; } = string.Empty;

        public DateTime OccurredOnUtc { get; set; }

        public DateTime NextAttemptOnUtc { get; set; }

        public DateTime? ProcessedOnUtc { get; set; }

        public DateTime? LockedUntilUtc { get; set; }

        public Guid? LockToken { get; set; }

        public int RetryCount { get; set; }

        public string? LastError { get; set; }

        public DateTime? DeadLetteredOnUtc { get; set; }
    }
}
