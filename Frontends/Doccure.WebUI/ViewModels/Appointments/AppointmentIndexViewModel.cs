using Doccure.WebUI.Dtos.AppointmentDtos;

namespace Doccure.WebUI.ViewModels.Appointments;

public sealed class AppointmentIndexViewModel
{
    public IReadOnlyList<ResultAppointmentDto> Appointments { get; init; } = [];
    public IReadOnlyDictionary<string, string> DoctorNames { get; init; }
        = new Dictionary<string, string>(StringComparer.Ordinal);
    public bool CanCreate { get; init; }
    public bool CanManage { get; init; }
    public string? DataWarningMessage { get; init; }
    public string Heading { get; init; } = "Randevular";
}
