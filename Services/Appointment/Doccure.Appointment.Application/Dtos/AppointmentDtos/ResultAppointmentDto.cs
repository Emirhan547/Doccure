

namespace Doccure.Appointment.Application.Dtos.AppointmentDtos;

public sealed record ResultAppointmentDto(
    int AppointmentId,
    string DoctorId,
    DateTime AppointmentDate,
    string Status,
    decimal Price);