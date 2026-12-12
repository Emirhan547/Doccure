namespace Doccure.SearchService.Dtos.DoctorDtos
{
    public class DoctorDto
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
}
