namespace Doccure.WebUI.Dtos.AppointmentDtos;

public sealed class CreateAppointmentRequest
{
    public string DoctorId { get; set; } = string.Empty;
    public string? PatientId { get; set; }
    public DateTime AppointmentDate { get; set; }
}
