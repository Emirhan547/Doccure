using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Doccure.QueueService.Services;

public sealed class DoctorMembershipResolver(IHttpClientFactory httpClientFactory)
    : IDoctorMembershipResolver
{
    public async Task<DoctorMembership?> ResolveAsync(
        string? accessToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return null;
        }

        var client = httpClientFactory.CreateClient("DoctorService");
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "api/doctors/me/signalr-membership");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await client.SendAsync(request, cancellationToken);

        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Forbidden or HttpStatusCode.Unauthorized)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<DoctorMembership>(
            cancellationToken: cancellationToken);
    }
}
