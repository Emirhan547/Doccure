using Doccure.QueueService.Context;
using Doccure.Shared.Security;
using Microsoft.EntityFrameworkCore;

namespace Doccure.QueueService.Extensions;

public static class QueueServiceRegistration
{
    public static IServiceCollection AddQueueServiceExt(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDoccureJwtAuthentication(configuration, "/queueHub");

        services.AddDbContext<QueueContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("SqlServer")));

        services.AddSignalR();

        var allowedOrigins = configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>();

        if (allowedOrigins is null || allowedOrigins.Length == 0)
        {
            throw new InvalidOperationException("Cors:AllowedOrigins must contain at least one allowed origin.");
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

        return services;
    }
}
