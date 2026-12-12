using MediatR;

namespace Doccure.Appointment.Application.Features.Appointments.Commands.DeleteAppointment;
public sealed record DeleteAppointmentCommand(int AppointmentId) : IRequest;

