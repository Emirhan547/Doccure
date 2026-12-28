namespace Doccure.WebUI.Dtos.PrescriptionDtos;

public sealed class ResultPrescriptionDto
{
    public int PrescriptionId { get; set; }
    public int AppointmentId { get; set; }
    public string DoctorId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public List<PrescriptionItemDto> PrescriptionItems { get; set; } = [];
}
