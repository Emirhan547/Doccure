using Doccure.Contracts.Appointments;
using Doccure.QueueService.Services;
using MassTransit;

namespace Doccure.QueueService.Consumers;

public sealed class AppointmentCancelledConsumer(
    AppointmentEventProcessor processor,
    ILogger<AppointmentCancelledConsumer> logger)
    : IConsumer<AppointmentCancelledIntegrationEvent>
{
    public async Task Consume(ConsumeContext<AppointmentCancelledIntegrationEvent> context)
    {
        var message = context.Message;
        await processor.ProcessAsync(
            new AppointmentEventNotification(
                message.EventId,
                message.AppointmentId,
                message.DoctorId,
                message.PatientId,
                message.BranchId,
                message.AppointmentDate,
                message.Price,
                "Cancelled",
                message.OccurredOnUtc,
                message.CancelledAtUtc,
                message.CancellationReason),
            "AppointmentCancelled",
            context.CancellationToken);

        logger.LogInformation(
            "AppointmentCancelled event {EventId} processed for appointment {AppointmentId}.",
            message.EventId,
            message.AppointmentId);
    }
}
