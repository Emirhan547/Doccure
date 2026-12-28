using Doccure.WebUI.Dtos.AppointmentDtos;
using Doccure.WebUI.Dtos.PrescriptionDtos;

namespace Doccure.WebUI.ViewModels.Prescription;

public sealed class AppointmentPrescriptionViewModel
{
    public GetAppointmentByIdDto Appointment { get; set; } = new();
    public ResultPrescriptionDto? Prescription { get; set; }
    public string? PatientName { get; set; }
    public bool CanCreate { get; set; }
}
