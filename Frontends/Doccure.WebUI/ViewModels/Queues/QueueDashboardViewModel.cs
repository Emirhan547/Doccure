using Doccure.WebUI.Dtos.BranchDtos;
using Doccure.WebUI.Dtos.PatientServices;
using Doccure.WebUI.Dtos.QueueDtos;

namespace Doccure.WebUI.ViewModels.Queue;

public sealed class QueueDashboardViewModel
{
    public IReadOnlyList<ResultPatientQueueDto> Items { get; init; } = [];
    public IReadOnlyList<ResultBranchDto> Branches { get; init; } = [];
    public IReadOnlyList<ResultPatientDto> Patients { get; init; } = [];
    public ResultPatientQueueDto? CurrentPatient { get; init; }
    public string HubUrl { get; init; } = string.Empty;
    public string HubTokenUrl { get; init; } = string.Empty;
    public string? DataWarningMessage { get; init; }
}
