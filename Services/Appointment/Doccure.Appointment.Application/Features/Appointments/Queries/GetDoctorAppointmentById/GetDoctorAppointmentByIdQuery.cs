using Doccure.Appointment.Application.Dtos.AppointmentDtos;
using MediatR;

namespace Doccure.Appointment.Application.Features.Appointments.Queries.GetDoctorAppointmentById;

public sealed record GetDoctorAppointmentByIdQuery(int AppointmentId, string DoctorId)
    : IRequest<GetAppointmentByIdDto?>;
