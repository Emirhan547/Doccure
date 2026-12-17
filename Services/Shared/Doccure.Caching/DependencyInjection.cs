using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace Doccure.Caching;

public static class DependencyInjection
{
    public static IServiceCollection AddDoccureRedisCache(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration["RedisSettings:ConnectionString"];
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "RedisSettings:ConnectionString must be configured for this service.");
        }

        // ConnectionMultiplexer is thread-safe and shared for the lifetime of this service.
        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(connectionString));

        services.AddSingleton<IDoccureCache, DoccureRedisCache>();
        return services;
    }
}