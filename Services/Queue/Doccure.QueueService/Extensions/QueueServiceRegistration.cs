using Doccure.Observability;
using Doccure.Caching;
using Doccure.Messaging;
using Doccure.QueueService.Consumers;
using Doccure.QueueService.Context;
using Doccure.QueueService.Services;
using Doccure.Shared.Security;
using Microsoft.EntityFrameworkCore;

namespace Doccure.QueueService.Extensions;

public static class QueueServiceRegistration
{
    public static IServiceCollection AddQueueServiceExt(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDoccureJwtAuthentication(configuration, "/queueHub");

        var connectionString = configuration.GetConnectionString("SqlServer");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'SqlServer' is not configured for QueueService.");
        }

        services.AddDbContext<QueueContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddDoccureDbContextHealthCheck<QueueContext>("sqlserver");
        services.AddDoccureRabbitMqHealthCheck(configuration);

        var redisConnectionString = configuration["RedisSettings:ConnectionString"];
        if (string.IsNullOrWhiteSpace(redisConnectionString))
        {
            throw new InvalidOperationException(
                "RedisSettings:ConnectionString must be configured for QueueService SignalR scale-out.");
        }

        // Register the shared multiplexer for readiness checks and use Redis as
        // the SignalR backplane so notifications reach clients on every replica.
        services.AddDoccureRedisCache(configuration);
        services.AddDoccureRedisHealthCheck();
        services.AddSignalR().AddStackExchangeRedis(redisConnectionString, options =>
        {
            options.Configuration.ChannelPrefix = StackExchange.Redis.RedisChannel.Literal("Doccure:Queue");
        });
        services.AddScoped<AppointmentEventProcessor>();
        services.AddHttpContextAccessor();

        var doctorServiceUrl = configuration["ServiceUrls:Doctor"];
        if (!Uri.TryCreate(doctorServiceUrl, UriKind.Absolute, out var doctorServiceUri) ||
            (doctorServiceUri.Scheme != Uri.UriSchemeHttp &&
             doctorServiceUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException(
                "ServiceUrls:Doctor must be a valid absolute HTTP(S) URL for QueueService.");
        }

        services.AddHttpClient("DoctorService", client =>
        {
            client.BaseAddress = doctorServiceUri;
        });
        services.AddScoped<IDoctorMembershipResolver, DoctorMembershipResolver>();

        var allowedOrigins = configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>();

        if (allowedOrigins is null || allowedOrigins.Length == 0)
        {
            throw new InvalidOperationException(
                "Cors:AllowedOrigins must contain at least one allowed origin.");
        }

        services.AddCors(options =>
        {
            options.AddPolicy("SignalRCorsPolicy", policy =>
            {
                policy
                    .WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        services.AddDoccureRabbitMq(
            configuration,
            registration =>
            {
                registration.AddConsumer<AppointmentCreatedConsumer>();
                registration.AddConsumer<AppointmentUpdatedConsumer>();
                registration.AddConsumer<AppointmentCancelledConsumer>();
            });

        return services;
    }
}
