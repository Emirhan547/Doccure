namespace Doccure.WebUI.Dtos.AppointmentDtos;

public sealed class GetAppointmentByIdDto
{
    public int AppointmentId { get; set; }
    public string DoctorId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
