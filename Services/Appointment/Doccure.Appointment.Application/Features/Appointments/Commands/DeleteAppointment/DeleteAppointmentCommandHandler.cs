using Doccure.Appointment.Application.Abstractions.Persistence;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doccure.Appointment.Application.Features.Appointments.Commands.DeleteAppointment;
public sealed class DeleteAppointmentCommandHandler(IAppointmentRepository appointmentRepository)
    : IRequestHandler<DeleteAppointmentCommand>
{
    public async Task Handle(DeleteAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await appointmentRepository.GetByIdAsync(request.AppointmentId, cancellationToken)
            ?? throw new KeyNotFoundException($"Appointment '{request.AppointmentId}' was not found.");

        await appointmentRepository.DeleteAsync(appointment, cancellationToken);
    }
}
