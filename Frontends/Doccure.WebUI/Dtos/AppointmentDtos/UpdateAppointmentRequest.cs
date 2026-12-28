namespace Doccure.WebUI.Dtos.AppointmentDtos;

public sealed class UpdateAppointmentRequest
{
    public int AppointmentId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = "Pending";
}
