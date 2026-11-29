
namespace Doccure.DoctorService.Dtos.DoctorDtos;

public sealed record CreateDoctorDto(
    string Name,
    string Surname,
    string BranchId,
    string Email,
    string Phone,
    string ImageUrl,
    string About,
    int ExperienceYear,
    decimal PricePerHour,
    List<EducationDto> Educations,
    List<ExperienceDto> Experiences,
    List<AwardDto> Awards,
    List<LocationDto> Locations,
    List<string> Services,
    List<string> Specializations
);