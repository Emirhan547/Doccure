using Doccure.Appointment.Application.Dtos.AppointmentDtos;
using MediatR;
namespace Doccure.Appointment.Application.Features.Appointments.Queries.GetAllAppointments;
public sealed record GetAllAppointmentsQuery : IRequest<IReadOnlyList<ResultAppointmentDto>>;
