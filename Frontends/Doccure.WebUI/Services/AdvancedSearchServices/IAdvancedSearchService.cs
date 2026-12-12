namespace Doccure.WebUI.Services.AdvancedSearchServices
{
    public interface IAdvancedSearchService
    {
        Task<string> SearchDoctorsAsync(string queryString);
        Task<string> AutocompleteAsync(string term);
    }
}
