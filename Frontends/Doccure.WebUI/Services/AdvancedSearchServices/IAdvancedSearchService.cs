using Doccure.WebUI.Dtos.AdvancedSearchDtos;

namespace Doccure.WebUI.Services.AdvancedSearchServices;

public interface IAdvancedSearchService
{
    Task<string> SearchDoctorsAsync(string queryString);
    Task<string> AutocompleteAsync(string term);
    Task<string> GetAggregationsAsync(CancellationToken cancellationToken = default);
    Task<SearchDoctorDataDto?> GetDoctorDataByIdAsync(int id, CancellationToken cancellationToken = default);
}
