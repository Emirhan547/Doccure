namespace Doccure.WebUI.Dtos.AdvancedSearchDtos;

public sealed class PublicSearchAggregationsDto
{
    public long TotalDoctor { get; set; }
    public List<PublicSearchAggregationBucketDto> Specialities { get; set; } = [];
    public List<PublicSearchAggregationBucketDto> Cities { get; set; } = [];
    public List<PublicSearchAggregationBucketDto> Branches { get; set; } = [];
    public double? AverageRating { get; set; }
}

public sealed class PublicSearchAggregationBucketDto
{
    public string Name { get; set; } = string.Empty;
    public long Count { get; set; }
}
