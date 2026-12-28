namespace Doccure.WebUI.Dtos.AdvancedSearchDtos;

/// <summary>
/// Public search-index projection. Its integer Id is NOT the DoctorService MongoDB ObjectId.
/// Do not pass this value to AppointmentService.
/// </summary>
public sealed class SearchDoctorDataDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Speciality { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public double Rating { get; set; }
    public int ExperienceYear { get; set; }
    public bool IsAvailable { get; set; }
}
