using Doccure.PatientService.Dtos.PatientDtos;

namespace Doccure.PatientService.Services.PatientServices;

public interface IPatientService
{
    Task<List<ResultPatientDto>> GetAllPatientsAsync();

    Task<List<DoctorPatientDto>> GetMyPatientsAsync(CancellationToken cancellationToken = default);

    Task<int?> GetPatientIdByAppUserIdAsync(
        string appUserId,
        CancellationToken cancellationToken = default);
    Task<bool> ExistsByAppUserIdAsync(string appUserId, CancellationToken cancellationToken = default);

    Task<int> EnsureProfileExistsAsync(string appUserId, CancellationToken cancellationToken = default);
}
