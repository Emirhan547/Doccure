using Doccure.WebUI.Dtos.AppointmentDtos;

namespace Doccure.WebUI.ViewModels.Appointments;

public sealed class AppointmentDetailsViewModel
{
    public GetAppointmentByIdDto Appointment { get; init; } = new();
    public string DoctorName { get; init; } = "Doktor bilgisi";
    public bool CanManage { get; init; }
    public bool ShowPatientIdentifier { get; init; }
}
