using System.Net;
using Doccure.WebUI.Dtos.AdvancedSearchDtos;
using Doccure.WebUI.Infrastructure.Http;
using Newtonsoft.Json;

namespace Doccure.WebUI.Services.AdvancedSearchServices;

public sealed class AdvancedSearchService(HttpClient httpClient) : IAdvancedSearchService
{
    public async Task<string> SearchDoctorsAsync(string queryString)
    {
        using var response = await httpClient.GetAsync($"api/advancedsearchs/search?{queryString}");
        await response.EnsureGatewaySuccessAsync();
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string> AutocompleteAsync(string term)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(term);
        using var response = await httpClient.GetAsync(
            $"api/advancedsearchs/autocomplete?term={Uri.EscapeDataString(term)}");
        await response.EnsureGatewaySuccessAsync();
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string> GetAggregationsAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            "api/advancedsearchs/aggregations", cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
        return await response.Content.ReadAsStringAsync(cancellationToken);
    }

    public async Task<SearchDoctorDataDto?> GetDoctorDataByIdAsync(
        int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));

        using var response = await httpClient.GetAsync(
            $"api/doctordatas/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound) return null;

        await response.EnsureGatewaySuccessAsync(cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonConvert.DeserializeObject<SearchDoctorDataDto>(json);
    }
}
