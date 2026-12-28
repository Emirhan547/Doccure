using Doccure.Appointment.Application.Abstractions.Messaging;
using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Contracts.Appointments;
using MediatR;

namespace Doccure.Appointment.Application.Features.Appointments.Commands.UpdateAppointment;

public sealed class UpdateAppointmentCommandHandler(IAppointmentRepository appointmentRepository,IOutboxWriter outboxWriter,IUnitOfWork unitOfWork): IRequestHandler<UpdateAppointmentCommand>
{
    public async Task Handle(UpdateAppointmentCommand request, CancellationToken cancellationToken)
    {
        await unitOfWork.ExecuteInTransactionAsync(async transactionToken =>
        {
            var appointment = await appointmentRepository.GetByIdAsync(request.AppointmentId,transactionToken)
                ?? throw new KeyNotFoundException($"Appointment '{request.AppointmentId}' was not found.");
            appointment.AppointmentDate = request.AppointmentDate;
            appointment.Status = request.Status.Trim();
            await appointmentRepository.UpdateAsync(appointment, transactionToken);
            var occurredOnUtc = DateTime.UtcNow;
            if (string.Equals(appointment.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                await outboxWriter.AddAsync(new AppointmentCancelledIntegrationEvent(EventId: Guid.NewGuid(),
                        OccurredOnUtc: occurredOnUtc,
                        AppointmentId: appointment.AppointmentId,
                        DoctorId: appointment.DoctorId,
                        PatientId: appointment.PatientId,
                        AppointmentDate: appointment.AppointmentDate,
                        Price: appointment.Price,
                        CancelledAtUtc: occurredOnUtc,
                        CancellationReason: "Appointment status changed to Cancelled.",
                        BranchId: appointment.BranchId),
                    transactionToken);
            }
            else
            {
                await outboxWriter.AddAsync(
                    new AppointmentUpdatedIntegrationEvent(
                        EventId: Guid.NewGuid(),
                        OccurredOnUtc: occurredOnUtc,
                        AppointmentId: appointment.AppointmentId,
                        DoctorId: appointment.DoctorId,
                        PatientId: appointment.PatientId,
                        AppointmentDate: appointment.AppointmentDate,
                        Status: appointment.Status,
                        Price: appointment.Price,
                        BranchId: appointment.BranchId),
                    transactionToken);
            }
            await unitOfWork.SaveChangesAsync(transactionToken);
            return true;
        }, cancellationToken);
    }
}
