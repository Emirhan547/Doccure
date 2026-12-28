using Doccure.WebUI.Dtos.PrescriptionDtos;

namespace Doccure.WebUI.ViewModels.Prescription;

public sealed class DoctorPrescriptionIndexViewModel
{
    public IReadOnlyList<ResultPrescriptionDto> Prescriptions { get; init; } = [];
    public IReadOnlyDictionary<string, string> PatientNames { get; init; } =
        new Dictionary<string, string>(StringComparer.Ordinal);
}
