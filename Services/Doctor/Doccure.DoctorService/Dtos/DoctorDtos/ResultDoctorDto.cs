
namespace Doccure.DoctorService.Dtos.DoctorDtos;

public sealed record ResultDoctorDto(string DoctorId, string Name, string Surname, string BranchId, string ImageUrl, int ExperienceYear, decimal PricePerHour);

  