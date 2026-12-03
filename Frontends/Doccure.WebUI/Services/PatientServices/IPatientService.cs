using Doccure.WebUI.Dtos.PatientServices;

namespace Doccure.WebUI.Services.PatientServices
{
    public interface IPatientService
    {
        Task<List<ResultPatientDto>> GetAllPatientsAsync();
    }
}
