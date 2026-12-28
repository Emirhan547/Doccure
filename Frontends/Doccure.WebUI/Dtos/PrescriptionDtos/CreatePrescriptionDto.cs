namespace Doccure.WebUI.Dtos.PrescriptionDtos;

public sealed class CreatePrescriptionDto
{
    public int AppointmentId { get; set; }
    public List<PrescriptionItemDto> PrescriptionItems { get; set; } = [];
}
