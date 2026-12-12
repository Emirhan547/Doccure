using MediatR;


namespace Doccure.Appointment.Application.Features.Appointments.Commands.UpdateAppointment;
public sealed record UpdateAppointmentCommand(
    int AppointmentId,
    DateTime AppointmentDate,
    string Status) : IRequest;
