namespace Doccure.WebUI.Services.AdvancedSearchServices
{
    public class AdvancedSearchService(HttpClient _httpClient) : IAdvancedSearchService
    {
        public async Task<string> SearchDoctorsAsync(string queryString)
        {
            var response = await _httpClient.GetAsync($"api/AdvancedSearch/search?{queryString}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> AutocompleteAsync(string term)
        {
            var response =
                await _httpClient.GetAsync(
                    $"api/AdvancedSearch/autocomplete?term={Uri.EscapeDataString(term)}"
                );

            var content =await response.Content.ReadAsStringAsync();

            return content;
        }
    }
}
