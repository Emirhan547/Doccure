using Doccure.Contracts.Appointments;
using Doccure.QueueService.Context;
using Doccure.QueueService.Entities;
using Doccure.QueueService.Hubs;
using MassTransit;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Doccure.QueueService.Consumers;

public sealed class AppointmentCreatedConsumer(
    QueueContext queueContext,
    IHubContext<QueueHub> hubContext,
    ILogger<AppointmentCreatedConsumer> logger)
    : IConsumer<AppointmentCreatedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<AppointmentCreatedIntegrationEvent> context)
    {
        var message = context.Message;

        var appointment = await queueContext.ScheduledAppointments
            .SingleOrDefaultAsync(
                item => item.AppointmentId == message.AppointmentId,
                context.CancellationToken);

        if (appointment is null)
        {
            appointment = new ScheduledAppointmentProjection
            {
                AppointmentId = message.AppointmentId,
                EventId = message.EventId,
                DoctorId = message.DoctorId,
                BranchId = message.BranchId,
                PatientId = message.PatientId,
                AppointmentDate = message.AppointmentDate,
                Price = message.Price,
                ReceivedAtUtc = DateTime.UtcNow
            };

            await queueContext.ScheduledAppointments.AddAsync(appointment, context.CancellationToken);
            await queueContext.SaveChangesAsync(context.CancellationToken);
        }

        // AppointmentId is the projection's primary key. Re-delivered events
        // do not create a second read-model record.
        if (appointment.NotificationSentAtUtc is not null)
        {
            logger.LogDebug(
                "AppointmentCreated event {EventId} was already processed for appointment {AppointmentId}.",
                message.EventId,
                message.AppointmentId);
            return;
        }

        var doctorNotification = new
        {
            message.EventId,
            message.AppointmentId,
            message.PatientId,
            message.BranchId,
            message.AppointmentDate,
            message.Price
        };

        var patientNotification = new
        {
            message.EventId,
            message.AppointmentId,
            message.DoctorId,
            message.AppointmentDate
        };

        var branchNotification = new
        {
            message.EventId,
            message.AppointmentId,
            message.DoctorId,
            message.AppointmentDate
        };

        var adminNotification = new
        {
            message.EventId,
            message.AppointmentId,
            message.DoctorId,
            message.BranchId,
            message.PatientId,
            message.AppointmentDate,
            message.Price
        };

        await hubContext.Clients
            .Group(QueueHubGroups.Doctor(message.DoctorId))
            .SendAsync("AppointmentCreated", doctorNotification, context.CancellationToken);

        await hubContext.Clients
            .Group(QueueHubGroups.Patient(message.PatientId))
            .SendAsync("AppointmentCreated", patientNotification, context.CancellationToken);

        if (!string.IsNullOrWhiteSpace(message.BranchId))
        {
            await hubContext.Clients
                .Group(QueueHubGroups.Branch(message.BranchId))
                .SendAsync("BranchAppointmentCreated", branchNotification, context.CancellationToken);
        }
        else
        {
            logger.LogWarning(
                "AppointmentCreated event {EventId} has no BranchId; branch notification was skipped.",
                message.EventId);
        }

        await hubContext.Clients
            .Group(QueueHubGroups.Admins)
            .SendAsync("AppointmentCreated", adminNotification, context.CancellationToken);

        appointment.NotificationSentAtUtc = DateTime.UtcNow;
        await queueContext.SaveChangesAsync(context.CancellationToken);
    }
}
