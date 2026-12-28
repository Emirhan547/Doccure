using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Application.Dtos.AppointmentDtos;
using Mapster;
using MediatR;

namespace Doccure.Appointment.Application.Features.Appointments.Queries.GetDoctorAppointmentById;

public sealed class GetDoctorAppointmentByIdQueryHandler(
    IAppointmentRepository appointmentRepository)
    : IRequestHandler<GetDoctorAppointmentByIdQuery, GetAppointmentByIdDto?>
{
    public async Task<GetAppointmentByIdDto?> Handle(
        GetDoctorAppointmentByIdQuery request,
        CancellationToken cancellationToken)
    {
        var appointment = await appointmentRepository.GetByIdAndDoctorIdAsync(
            request.AppointmentId,
            request.DoctorId,
            cancellationToken);

        return appointment?.Adapt<GetAppointmentByIdDto>();
    }
}
