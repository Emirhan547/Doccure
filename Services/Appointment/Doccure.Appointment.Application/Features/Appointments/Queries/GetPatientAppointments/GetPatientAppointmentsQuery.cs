using Doccure.Appointment.Application.Dtos.AppointmentDtos;
using MediatR;
namespace Doccure.Appointment.Application.Features.Appointments.Queries.GetPatientAppointments;
public sealed record GetPatientAppointmentsQuery(string PatientId): IRequest<IReadOnlyList<ResultAppointmentDto>>;
