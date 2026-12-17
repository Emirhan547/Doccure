using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

namespace Doccure.Observability.HealthChecks;

public sealed class RedisHealthCheck(IConnectionMultiplexer connection) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!connection.IsConnected)
            {
                return HealthCheckResult.Unhealthy("Redis connection is not established.");
            }

            await connection.GetDatabase().PingAsync();
            return HealthCheckResult.Healthy("Redis is reachable.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("Redis is not reachable.", exception);
        }
    }
}
