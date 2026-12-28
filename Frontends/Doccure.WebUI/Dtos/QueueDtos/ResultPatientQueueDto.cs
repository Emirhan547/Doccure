namespace Doccure.WebUI.Dtos.QueueDtos;

public sealed class ResultPatientQueueDto
{
    public int PatientQueueId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string? PatientId { get; set; }
    public string? BranchId { get; set; }
    public int QueueNumber { get; set; }
    public string Status { get; set; } = "Waiting";
    public string? BranchName { get; set; }
    public string? AppointmentTime { get; set; }
}
