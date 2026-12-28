using Doccure.WebUI.Dtos.DoctorDtos;

namespace Doccure.WebUI.Services.DoctorServices;

public interface IDoctorService
{
    Task CreateDoctorAsync(CreateDoctorDto createDoctorDto);
    Task DeleteDoctorAsync(string id);
    Task<List<ResultDoctorDto>> GetAllDoctorsAsync();
    Task<GetByIdDoctorDto> GetDoctorByIdAsync(string id);
    Task UpdateDoctorAsync(UpdateDoctorDto updateDoctorDto);
}
