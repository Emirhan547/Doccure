using System.ComponentModel.DataAnnotations;

namespace Doccure.WebUI.Dtos.QueueDtos;

public sealed class CreatePatientQueueRequest
{
    [Required(ErrorMessage = "Hasta adı zorunludur.")]
    [StringLength(160)]
    public string PatientName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Sıra numarası pozitif olmalıdır.")]
    public int QueueNumber { get; set; }

    public string? PatientId { get; set; }
    public string? BranchId { get; set; }
    public string? BranchName { get; set; }
    public string? AppointmentTime { get; set; }
}
