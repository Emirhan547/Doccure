using Doccure.Appointment.Application.Abstractions.Messaging;
using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Contracts.Appointments;
using MediatR;

namespace Doccure.Appointment.Application.Features.Appointments.Commands.DeleteAppointment;
public sealed class DeleteAppointmentCommandHandler(
    IAppointmentRepository appointmentRepository,
    IOutboxWriter outboxWriter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteAppointmentCommand>
{
    public async Task Handle(DeleteAppointmentCommand request, CancellationToken cancellationToken)
    {
        await unitOfWork.ExecuteInTransactionAsync(async transactionToken =>
        {
            var appointment = await appointmentRepository.GetByIdAsync(request.AppointmentId,transactionToken)
                ?? throw new KeyNotFoundException($"Appointment '{request.AppointmentId}' was not found.");

            if (string.Equals(appointment.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            var cancelledAtUtc = DateTime.UtcNow;
            appointment.Status = "Cancelled";
            await appointmentRepository.UpdateAsync(appointment, transactionToken);
            await outboxWriter.AddAsync(new AppointmentCancelledIntegrationEvent(
                    EventId: Guid.NewGuid(),
                    OccurredOnUtc: cancelledAtUtc,
                    AppointmentId: appointment.AppointmentId,
                    DoctorId: appointment.DoctorId,
                    PatientId: appointment.PatientId,
                    AppointmentDate: appointment.AppointmentDate,
                    Price: appointment.Price,
                    CancelledAtUtc: cancelledAtUtc,
                    CancellationReason: "Cancelled through the appointment DELETE endpoint.",
                    BranchId: appointment.BranchId),transactionToken);
            await unitOfWork.SaveChangesAsync(transactionToken);
            return true;
        }, cancellationToken);
    }
}
