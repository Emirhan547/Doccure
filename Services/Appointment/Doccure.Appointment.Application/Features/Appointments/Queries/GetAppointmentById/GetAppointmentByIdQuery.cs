using Doccure.Appointment.Application.Dtos.AppointmentDtos;
using MediatR;

namespace Doccure.Appointment.Application.Features.Appointments.Queries.GetAppointmentById;
public sealed record GetAppointmentByIdQuery(int AppointmentId) : IRequest<GetAppointmentByIdDto?>;

