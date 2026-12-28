namespace Doccure.PatientService.Dtos.AppointmentDtos;

public sealed class DoctorAppointmentDto
{
    public int AppointmentId { get; set; }
    public string PatientId { get; set; } = string.Empty;
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
