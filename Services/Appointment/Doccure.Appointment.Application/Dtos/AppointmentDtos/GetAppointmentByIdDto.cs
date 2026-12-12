

namespace Doccure.Appointment.Application.Dtos.AppointmentDtos;
public sealed record GetAppointmentByIdDto(
    int AppointmentId,
    string DoctorId,
    string PatientId,
    DateTime AppointmentDate,
    string Status,
    decimal Price);
