namespace Doccure.WebUI.ViewModels.Public;

public sealed class PublicHomeViewModel
{
    public long TotalDoctors { get; set; }
    public double? AverageRating { get; set; }
    public List<PublicSearchBucketViewModel> Specialities { get; set; } = [];
    public List<PublicSearchBucketViewModel> Cities { get; set; } = [];
    public List<PublicDoctorCardViewModel> FeaturedDoctors { get; set; } = [];
}

public sealed class PublicSearchBucketViewModel
{
    public string Name { get; set; } = string.Empty;
    public long Count { get; set; }
}

public sealed class PublicDoctorCardViewModel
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
