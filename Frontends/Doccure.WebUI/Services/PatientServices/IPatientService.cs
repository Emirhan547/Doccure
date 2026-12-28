using Doccure.WebUI.Dtos.PatientServices;

namespace Doccure.WebUI.Services.PatientServices;

public interface IPatientService
{
    Task<List<ResultPatientDto>> GetAllPatientsAsync(CancellationToken cancellationToken = default);
    Task<List<DoctorPatientDto>> GetMyPatientsAsync(CancellationToken cancellationToken = default);
    Task<int> GetMyMarketPatientIdAsync(CancellationToken cancellationToken = default);
    Task EnsureMyProfileAsync(CancellationToken cancellationToken = default);
}
