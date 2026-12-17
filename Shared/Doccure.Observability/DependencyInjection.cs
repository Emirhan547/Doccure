using Doccure.Observability.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using StackExchange.Redis;

namespace Doccure.Observability;

public static class DependencyInjection
{
    public static IServiceCollection AddDoccureMongoHealthCheck(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration["DatabaseSettingsKey:ConnectionString"];
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "DatabaseSettingsKey:ConnectionString must be configured for MongoDB.");
        }

        services.AddSingleton<IMongoClient>(_ => new MongoClient(connectionString));
        services.AddHealthChecks()
            .AddCheck<MongoDbHealthCheck>("mongodb", tags: ["ready"]);

        return services;
    }

    public static IServiceCollection AddDoccureRedisHealthCheck(
        this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck<RedisHealthCheck>("redis", tags: ["ready"]);

        return services;
    }

    public static IServiceCollection AddDoccureDbContextHealthCheck<TContext>(
        this IServiceCollection services,
        string name = "database")
        where TContext : DbContext
    {
        services.AddHealthChecks()
            .AddDbContextCheck<TContext>(name, tags: ["ready"]);

        return services;
    }

    public static IServiceCollection AddDoccureRabbitMqHealthCheck(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var host = configuration["RabbitMq:Host"] ?? "localhost";
        var port = configuration.GetValue<int?>("RabbitMq:Port") ?? 5672;

        services.AddHealthChecks().AddCheck(
            "rabbitmq",
            new TcpEndpointHealthCheck(host, port),
            tags: ["ready"],
            timeout: TimeSpan.FromSeconds(5));

        return services;
    }

    public static IServiceCollection AddDoccureElasticsearchHealthCheck(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var url = configuration["Elasticsearch:Url"];
        if (!Uri.TryCreate(url, UriKind.Absolute, out var endpoint))
        {
            throw new InvalidOperationException(
                "Elasticsearch:Url must be a valid absolute URL for the health check.");
        }

        var httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(5)
        };
        services.AddSingleton(httpClient);
        services.AddHealthChecks().AddCheck(
            "elasticsearch",
            new HttpEndpointHealthCheck(httpClient, endpoint),
            tags: ["ready"]);

        return services;
    }
}
