using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Doccure.OrderService.Services.PatientIdentity;

public sealed class CurrentOrderPatientResolver(
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor) : ICurrentOrderPatientResolver
{
    public async Task<int> ResolveAsync(CancellationToken cancellationToken = default)
    {
        var header = httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
        if (!AuthenticationHeaderValue.TryParse(header, out var authorization) ||
            !string.Equals(authorization.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(authorization.Parameter))
        {
            throw new UnauthorizedAccessException("A valid user access token is required.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, "api/patients/me/market-id");
        request.Headers.Authorization = authorization;
        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new KeyNotFoundException("The authenticated user has no patient profile.");
        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            throw new UnauthorizedAccessException("The user is not allowed to access a patient profile.");

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<CurrentPatientIdResponse>(
            cancellationToken: cancellationToken);
        if (result is null || result.PatientId <= 0)
            throw new InvalidOperationException("PatientService returned an invalid patient identifier.");

        return result.PatientId;
    }

    private sealed record CurrentPatientIdResponse(int PatientId);
}
