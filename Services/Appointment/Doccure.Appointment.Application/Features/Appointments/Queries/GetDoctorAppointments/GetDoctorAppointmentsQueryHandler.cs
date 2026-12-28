using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Application.Dtos.AppointmentDtos;
using Mapster;
using MediatR;

namespace Doccure.Appointment.Application.Features.Appointments.Queries.GetDoctorAppointments;

public sealed class GetDoctorAppointmentsQueryHandler(IAppointmentRepository appointmentRepository): IRequestHandler<GetDoctorAppointmentsQuery, IReadOnlyList<ResultAppointmentDto>>
{
    public async Task<IReadOnlyList<ResultAppointmentDto>> Handle(GetDoctorAppointmentsQuery request,CancellationToken cancellationToken)
    {
        var appointments = await appointmentRepository.GetByDoctorIdAsync(request.DoctorId,cancellationToken);
        return appointments.Adapt<List<ResultAppointmentDto>>();
    }
}
