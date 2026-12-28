using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Application.Dtos.AppointmentDtos;
using Mapster;
using MediatR;

namespace Doccure.Appointment.Application.Features.Appointments.Queries.GetPatientAppointments;

public sealed class GetPatientAppointmentsQueryHandler(IAppointmentRepository appointmentRepository): IRequestHandler<GetPatientAppointmentsQuery, IReadOnlyList<ResultAppointmentDto>>
{
    public async Task<IReadOnlyList<ResultAppointmentDto>> Handle(GetPatientAppointmentsQuery request,CancellationToken cancellationToken)
    {
        var appointments = await appointmentRepository.GetByPatientIdAsync(request.PatientId,cancellationToken);
        return appointments.Adapt<List<ResultAppointmentDto>>();
    }
}
