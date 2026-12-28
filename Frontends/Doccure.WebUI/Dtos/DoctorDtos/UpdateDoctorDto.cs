using Newtonsoft.Json;

namespace Doccure.WebUI.Dtos.DoctorDtos;

public sealed class UpdateDoctorDto
{
    // DoctorService accepts the key as Id. Keep the existing MVC property name
    // so current form binding can continue to use DoctorId.
    [JsonProperty("id")]
    public string DoctorId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string About { get; set; } = string.Empty;
    public int ExperienceYear { get; set; }
    public decimal PricePerHour { get; set; }
    public List<EducationDto> Educations { get; set; } = [];
    public List<ExperienceDto> Experiences { get; set; } = [];
    public List<AwardDto> Awards { get; set; } = [];
    public List<LocationDto> Locations { get; set; } = [];
    public List<string> Services { get; set; } = [];
    public List<string> Specializations { get; set; } = [];
}
