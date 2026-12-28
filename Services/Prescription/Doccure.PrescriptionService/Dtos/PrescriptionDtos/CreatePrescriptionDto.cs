namespace Doccure.PrescriptionService.Dtos.PrescriptionDtos;

public class CreatePrescriptionDto
{
    public int AppointmentId { get; set; }

    // These are overwritten by PrescriptionsController using trusted appointment/doctor data.
    public string DoctorId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;

    public List<PrescriptionItemDto> PrescriptionItems { get; set; } = [];
}
