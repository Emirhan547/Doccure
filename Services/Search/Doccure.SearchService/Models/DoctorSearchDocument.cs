namespace Doccure.SearchService.Models
{
    public class DoctorSearchDocument
    {
        public int DoctorId { get; set; }
        public string FullName { get; set; }
        public string Speciality { get; set; }
        public string BranchName { get; set; }
        public string City { get; set; }
        public double Rating { get; set; }
        public int ExperienceYear { get; set; }
        public bool IsAvailable { get; set; }
        public string ImageUrl { get; set; }
    }
}
