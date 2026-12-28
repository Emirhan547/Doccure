using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Doccure.MarketService.Services.PatientIdentity;

public sealed class CurrentPatientResolver(
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor) : ICurrentPatientResolver
{
    public async Task<int> ResolveAsync(CancellationToken cancellationToken = default)
    {
        var authorizationHeader = httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(authorizationHeader) ||
            !AuthenticationHeaderValue.TryParse(authorizationHeader, out var authorization))
        {
            throw new UnauthorizedAccessException("A valid user access token is required.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, "api/patients/me/market-id");
        request.Headers.Authorization = authorization;

        using var response = await httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new KeyNotFoundException("The authenticated user does not have a patient profile.");
        }

        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            throw new UnauthorizedAccessException("The current user is not allowed to access a patient profile.");
        }

        response.EnsureSuccessStatusCode();

        var patient = await response.Content.ReadFromJsonAsync<CurrentPatientIdResponse>(
            cancellationToken: cancellationToken);

        if (patient is null || patient.PatientId <= 0)
        {
            throw new InvalidOperationException("PatientService returned an invalid patient identifier.");
        }

        return patient.PatientId;
    }
}
