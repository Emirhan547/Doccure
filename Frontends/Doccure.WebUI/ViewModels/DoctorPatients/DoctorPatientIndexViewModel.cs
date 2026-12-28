using Doccure.WebUI.Dtos.PatientServices;

namespace Doccure.WebUI.ViewModels.DoctorPatients;

public sealed class DoctorPatientIndexViewModel
{
    public IReadOnlyList<DoctorPatientDto> Patients { get; init; } = [];
    public string SearchTerm { get; init; } = string.Empty;
}
