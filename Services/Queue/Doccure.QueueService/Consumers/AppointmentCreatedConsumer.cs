using Doccure.Contracts.Appointments;
using Doccure.QueueService.Services;
using MassTransit;

namespace Doccure.QueueService.Consumers;

public sealed class AppointmentCreatedConsumer(
    AppointmentEventProcessor processor,
    ILogger<AppointmentCreatedConsumer> logger)
    : IConsumer<AppointmentCreatedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<AppointmentCreatedIntegrationEvent> context)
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
                "Pending",
                message.OccurredOnUtc),
            "AppointmentCreated",
            context.CancellationToken);

        logger.LogInformation(
            "AppointmentCreated event {EventId} processed for appointment {AppointmentId}.",
            message.EventId,
            message.AppointmentId);
    }
}
