namespace Doccure.WebUI.Dtos.DoctorDtos;

// Matches the lightweight ResultDoctorDto returned by DoctorService GET /api/doctors.
public sealed class ResultDoctorDto
{
    public string DoctorId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int ExperienceYear { get; set; }
    public decimal PricePerHour { get; set; }
}
