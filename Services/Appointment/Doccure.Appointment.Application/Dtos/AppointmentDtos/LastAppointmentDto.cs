

namespace Doccure.Appointment.Application.Dtos.AppointmentDtos;
public sealed record LastAppointmentDto(
    int AppointmentId,
    string DoctorId,
    string? BranchId,
    DateTime AppointmentDate,
    string? Diagnosis,
    string Status);

