using System.Net;
using System.Net.Http.Json;
using Doccure.WebUI.Dtos.QueueDtos;
using Doccure.WebUI.Infrastructure.Http;
using Newtonsoft.Json;

namespace Doccure.WebUI.Services.QueueServices;

public sealed class QueueService(HttpClient httpClient) : IQueueService
{
    public async Task<List<ResultPatientQueueDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync("api/queues", cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonConvert.DeserializeObject<List<ResultPatientQueueDto>>(json) ?? [];
    }

    public async Task<ResultPatientQueueDto?> GetCurrentAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync("api/queues/current", cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return string.IsNullOrWhiteSpace(json) || json.Trim() == "null"
            ? null
            : JsonConvert.DeserializeObject<ResultPatientQueueDto>(json);
    }

    public async Task CreateAsync(
        CreatePatientQueueRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        using var response = await httpClient.PostAsJsonAsync("api/queues", request, cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
    }

    public async Task CallPatientAsync(int patientQueueId, CancellationToken cancellationToken = default)
    {
        if (patientQueueId <= 0)
            throw new ArgumentOutOfRangeException(nameof(patientQueueId));

        using var response = await httpClient.PostAsync(
            $"api/queues/call/{patientQueueId}",
            content: null,
            cancellationToken: cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
    }
}
