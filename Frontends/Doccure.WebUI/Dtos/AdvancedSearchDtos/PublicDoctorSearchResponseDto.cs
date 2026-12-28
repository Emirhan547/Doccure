namespace Doccure.WebUI.Dtos.AdvancedSearchDtos;

public sealed class PublicDoctorSearchResponseDto
{
    public PublicDoctorSearchPaginationDto? Pagination { get; set; }
    public List<PublicDoctorSearchHitDto> Data { get; set; } = [];
}

public sealed class PublicDoctorSearchPaginationDto
{
    public long Total { get; set; }
}

public sealed class PublicDoctorSearchHitDto
{
    public PublicDoctorIndexDto? Doctor { get; set; }
}

public sealed class PublicDoctorIndexDto
{
    public int DoctorId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Speciality { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public double Rating { get; set; }
    public int ExperienceYear { get; set; }
    public bool IsAvailable { get; set; }
}
