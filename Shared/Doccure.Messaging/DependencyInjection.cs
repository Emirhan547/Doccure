using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Doccure.Messaging;

public static class DependencyInjection
{
    public static IServiceCollection AddDoccureRabbitMq(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<IBusRegistrationConfigurator>? configureBus = null)
    {
        var section = configuration.GetSection(RabbitMqOptions.SectionName);
        var options = new RabbitMqOptions
        {
            Host = section["Host"] ?? "localhost",
            VirtualHost = section["VirtualHost"] ?? "/",
            Username = section["Username"],
            Password = section["Password"]
        };

        if (string.IsNullOrWhiteSpace(options.Host))
        {
            throw new InvalidOperationException("RabbitMq:Host must be configured.");
        }

        if (string.IsNullOrWhiteSpace(options.Username) ||
            string.IsNullOrWhiteSpace(options.Password))
        {
            throw new InvalidOperationException(
                "RabbitMq:Username and RabbitMq:Password must be configured using User Secrets or environment variables.");
        }

        services.AddMassTransit(registration =>
        {
            registration.SetKebabCaseEndpointNameFormatter();

            // Retry is configured on each receive endpoint (rather than on
            // the entire bus) so it composes correctly with endpoint filters.
            registration.AddConfigureEndpointsCallback((_, endpoint) =>
            {
                endpoint.UseMessageRetry(retry => retry.Intervals(
                    TimeSpan.FromSeconds(1),
                    TimeSpan.FromSeconds(5),
                    TimeSpan.FromSeconds(10),
                    TimeSpan.FromSeconds(30)));
            });

            configureBus?.Invoke(registration);

            registration.UsingRabbitMq((context, bus) =>
            {
                bus.Host(options.Host, options.VirtualHost, host =>
                {
                    host.Username(options.Username);
                    host.Password(options.Password);
                });

                bus.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}
