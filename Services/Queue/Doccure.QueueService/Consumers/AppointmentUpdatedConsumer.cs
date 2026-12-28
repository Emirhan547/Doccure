using Doccure.Contracts.Appointments;
using Doccure.QueueService.Services;
using MassTransit;

namespace Doccure.QueueService.Consumers;

public sealed class AppointmentUpdatedConsumer(
    AppointmentEventProcessor processor,
    ILogger<AppointmentUpdatedConsumer> logger)
    : IConsumer<AppointmentUpdatedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<AppointmentUpdatedIntegrationEvent> context)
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
                message.Status,
                message.OccurredOnUtc),
            "AppointmentUpdated",
            context.CancellationToken);

        logger.LogInformation(
            "AppointmentUpdated event {EventId} processed for appointment {AppointmentId}.",
            message.EventId,
            message.AppointmentId);
    }
}
