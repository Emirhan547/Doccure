using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Doccure.Observability.HealthChecks;

public sealed class HttpEndpointHealthCheck(HttpClient httpClient, Uri endpoint) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await httpClient.GetAsync(
                endpoint,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return HealthCheckResult.Unhealthy(
                    $"Endpoint returned HTTP {(int)response.StatusCode}.");
            }

            return HealthCheckResult.Healthy("HTTP endpoint is reachable.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("HTTP endpoint is not reachable.", exception);
        }
    }
}
