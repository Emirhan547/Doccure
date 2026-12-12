using Doccure.Appointment.Application.Abstractions.Persistence;
using MediatR;


namespace Doccure.Appointment.Application.Features.Appointments.Commands.UpdateAppointment;

public sealed class UpdateAppointmentCommandHandler(IAppointmentRepository appointmentRepository): IRequestHandler<UpdateAppointmentCommand>
{
    public async Task Handle(UpdateAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await appointmentRepository.GetByIdAsync(request.AppointmentId, cancellationToken)
            ?? throw new KeyNotFoundException($"Appointment '{request.AppointmentId}' was not found.");

        appointment.AppointmentDate = request.AppointmentDate;
        appointment.Status = request.Status;

        await appointmentRepository.UpdateAsync(appointment, cancellationToken);
    }
}
