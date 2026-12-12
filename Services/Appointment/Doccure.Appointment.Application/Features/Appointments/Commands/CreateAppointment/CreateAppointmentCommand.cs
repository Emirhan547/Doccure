using MediatR;


namespace Doccure.Appointment.Application.Features.Appointments.Commands.CreateAppointment;
public sealed record CreateAppointmentCommand(
    string DoctorId,
    string PatientId,
    DateTime AppointmentDate,
    decimal Price) : IRequest<int>;
