using Doccure.Appointment.Application.Dtos.AppointmentDtos;
using MediatR;

namespace Doccure.Appointment.Application.Features.Appointments.Queries.GetLastAppointmentByPatientId;
public sealed record GetLastAppointmentByPatientIdQuery(string PatientId) : IRequest<LastAppointmentDto?>;

