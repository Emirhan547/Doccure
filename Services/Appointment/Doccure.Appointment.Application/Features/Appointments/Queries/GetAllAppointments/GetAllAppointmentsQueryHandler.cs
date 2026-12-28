using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Application.Dtos.AppointmentDtos;
using Mapster;
using MediatR;
namespace Doccure.Appointment.Application.Features.Appointments.Queries.GetAllAppointments;

public sealed class GetAllAppointmentsQueryHandler(IAppointmentRepository appointmentRepository): IRequestHandler<GetAllAppointmentsQuery, IReadOnlyList<ResultAppointmentDto>>
{
    public async Task<IReadOnlyList<ResultAppointmentDto>> Handle(GetAllAppointmentsQuery request, CancellationToken cancellationToken)
    {
        var appointments = await appointmentRepository.GetAllAsync(cancellationToken);
        return appointments.Adapt<List<ResultAppointmentDto>>();
    }
}