using Doccure.Appointment.Application.Dtos.AppointmentDtos;
using MediatR;

namespace Doccure.Appointment.Application.Features.Appointments.Queries.GetDoctorAppointments;

public sealed record GetDoctorAppointmentsQuery(string DoctorId): IRequest<IReadOnlyList<ResultAppointmentDto>>;
