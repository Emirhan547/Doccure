using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Application.Dtos.AppointmentDtos;
using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doccure.Appointment.Application.Features.Appointments.Queries.GetAppointmentById;

public sealed class GetAppointmentByIdQueryHandler(IAppointmentRepository appointmentRepository): IRequestHandler<GetAppointmentByIdQuery, GetAppointmentByIdDto?>
{
    public async Task<GetAppointmentByIdDto?> Handle(
        GetAppointmentByIdQuery request,
        CancellationToken cancellationToken)
    {
        var appointment = await appointmentRepository.GetByIdAsync(request.AppointmentId, cancellationToken);
        return appointment?.Adapt<GetAppointmentByIdDto>();
    }
}
