using Doccure.QueueService.Context;
using Doccure.QueueService.Entities;
using Doccure.QueueService.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Doccure.QueueService.Services;

/// <summary>
/// Applies appointment integration events to QueueService's read model and
/// sends targeted SignalR notifications. Event IDs let clients de-duplicate
/// a notification if a process crashes after sending but before persisting the acknowledgement.
/// </summary>
public sealed class AppointmentEventProcessor(
    QueueContext queueContext,
    IHubContext<QueueHub> hubContext,
    ILogger<AppointmentEventProcessor> logger)
{
    private static readonly TimeSpan NotificationLease = TimeSpan.FromSeconds(12);

    public async Task ProcessAsync(
        AppointmentEventNotification notification,
        string eventName,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notification);
        ArgumentException.ThrowIfNullOrWhiteSpace(eventName);

        var projection = await queueContext.ScheduledAppointments
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.AppointmentId == notification.AppointmentId,
                cancellationToken);

        if (projection is null)
        {
            projection = new ScheduledAppointmentProjection
            {
                AppointmentId = notification.AppointmentId,
                EventId = notification.EventId,
                DoctorId = notification.DoctorId,
                PatientId = notification.PatientId,
                BranchId = notification.BranchId,
                AppointmentDate = notification.AppointmentDate,
                Price = notification.Price,
                Status = notification.Status,
                LastEventOccurredOnUtc = notification.OccurredOnUtc,
                ReceivedAtUtc = DateTime.UtcNow
            };

            await queueContext.ScheduledAppointments.AddAsync(projection, cancellationToken);
            try
            {
                await queueContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Another consumer replica may have inserted this appointment first.
                queueContext.Entry(projection).State = EntityState.Detached;
                projection = await queueContext.ScheduledAppointments
                    .AsNoTracking()
                    .SingleOrDefaultAsync(
                        item => item.AppointmentId == notification.AppointmentId,
                        cancellationToken);

                if (projection is null)
                {
                    throw;
                }
            }
        }

        if (projection.EventId != Guid.Empty &&
            projection.EventId != notification.EventId &&
            notification.OccurredOnUtc < projection.LastEventOccurredOnUtc)
        {
            logger.LogDebug(
                "Ignoring out-of-order appointment event {EventId} for appointment {AppointmentId}.",
                notification.EventId,
                notification.AppointmentId);
            return;
        }

        if (projection.EventId != notification.EventId)
        {
            projection.EventId = notification.EventId;
            projection.DoctorId = notification.DoctorId;
            projection.PatientId = notification.PatientId;
            projection.BranchId = notification.BranchId;
            projection.AppointmentDate = notification.AppointmentDate;
            projection.Price = notification.Price;
            projection.Status = notification.Status;
            projection.LastEventOccurredOnUtc = notification.OccurredOnUtc;
            await queueContext.ScheduledAppointments
                .Where(item => item.AppointmentId == notification.AppointmentId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(item => item.EventId, notification.EventId)
                    .SetProperty(item => item.DoctorId, notification.DoctorId)
                    .SetProperty(item => item.PatientId, notification.PatientId)
                    .SetProperty(item => item.BranchId, notification.BranchId)
                    .SetProperty(item => item.AppointmentDate, notification.AppointmentDate)
                    .SetProperty(item => item.Price, notification.Price)
                    .SetProperty(item => item.Status, notification.Status)
                    .SetProperty(item => item.LastEventOccurredOnUtc, notification.OccurredOnUtc),
                    cancellationToken);
        }

        var lockToken = Guid.NewGuid();
        var now = DateTime.UtcNow;
        var claimedRows = await queueContext.ScheduledAppointments
            .Where(item =>
                item.AppointmentId == notification.AppointmentId &&
                item.EventId == notification.EventId &&
                item.LastNotifiedEventId != notification.EventId &&
                (item.NotificationLockedUntilUtc == null || item.NotificationLockedUntilUtc < now))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(item => item.NotificationLockToken, lockToken)
                .SetProperty(item => item.NotificationLockedUntilUtc, now.Add(NotificationLease)),
                cancellationToken);

        if (claimedRows == 0)
        {
            var current = await queueContext.ScheduledAppointments
                .AsNoTracking()
                .SingleAsync(item => item.AppointmentId == notification.AppointmentId, cancellationToken);

            if (current.EventId != notification.EventId ||
                current.LastNotifiedEventId == notification.EventId)
            {
                return;
            }

            // A competing delivery owns the short lease. Throwing keeps this
            // delivery retryable instead of silently acknowledging it.
            throw new InvalidOperationException(
                $"Appointment {notification.AppointmentId} is currently being processed by another consumer.");
        }

        try
        {
            var commonPayload = new
            {
                notification.EventId,
                notification.AppointmentId,
                notification.DoctorId,
                notification.PatientId,
                notification.BranchId,
                notification.AppointmentDate,
                notification.Price,
                notification.Status,
                notification.OccurredOnUtc,
                notification.CancelledAtUtc,
                notification.CancellationReason
            };

            await hubContext.Clients
                .Group(QueueHubGroups.Doctor(notification.DoctorId))
                .SendAsync(eventName, commonPayload, cancellationToken);

            await hubContext.Clients
                .Group(QueueHubGroups.Patient(notification.PatientId))
                .SendAsync(eventName, commonPayload, cancellationToken);

            if (!string.IsNullOrWhiteSpace(notification.BranchId))
            {
                await hubContext.Clients
                    .Group(QueueHubGroups.Branch(notification.BranchId))
                    .SendAsync($"Branch{eventName}", commonPayload, cancellationToken);
            }
            else
            {
                logger.LogWarning(
                    "Appointment event {EventId} has no BranchId; branch notification was skipped.",
                    notification.EventId);
            }

            await hubContext.Clients
                .Group(QueueHubGroups.Admins)
                .SendAsync(eventName, commonPayload, cancellationToken);

            var acknowledgedAtUtc = DateTime.UtcNow;
            await queueContext.ScheduledAppointments
                .Where(item =>
                    item.AppointmentId == notification.AppointmentId &&
                    item.NotificationLockToken == lockToken)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(item => item.LastNotifiedEventId, notification.EventId)
                    .SetProperty(item => item.NotificationSentAtUtc, acknowledgedAtUtc)
                    .SetProperty(item => item.NotificationLockToken, (Guid?)null)
                    .SetProperty(item => item.NotificationLockedUntilUtc, (DateTime?)null),
                    cancellationToken);
        }
        catch
        {
            await queueContext.ScheduledAppointments
                .Where(item =>
                    item.AppointmentId == notification.AppointmentId &&
                    item.NotificationLockToken == lockToken)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(item => item.NotificationLockToken, (Guid?)null)
                    .SetProperty(item => item.NotificationLockedUntilUtc, (DateTime?)null),
                    CancellationToken.None);
            throw;
        }
    }
}
