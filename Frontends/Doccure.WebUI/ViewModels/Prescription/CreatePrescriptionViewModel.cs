using System.ComponentModel.DataAnnotations;
using Doccure.WebUI.Dtos.AppointmentDtos;
using Doccure.WebUI.Dtos.PrescriptionDtos;

namespace Doccure.WebUI.ViewModels.Prescription;

public sealed class CreatePrescriptionViewModel
{
    [Range(1, int.MaxValue)]
    public int AppointmentId { get; set; }

    public GetAppointmentByIdDto? Appointment { get; set; }
    public string? PatientName { get; set; }

    [MinLength(1, ErrorMessage = "En az bir ilaç eklemelisin.")]
    public List<PrescriptionItemDto> PrescriptionItems { get; set; } = [new()];
}
