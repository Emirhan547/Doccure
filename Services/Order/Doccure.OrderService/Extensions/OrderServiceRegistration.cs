using Doccure.Observability;
using Doccure.Messaging;
using Doccure.OrderService.Services;
using Doccure.OrderService.Context;
using Doccure.Shared.Security;
using Doccure.OrderService.Security;
using Doccure.OrderService.Services.OrderDetailServices;
using Doccure.OrderService.Services.OrderServices;
using Doccure.OrderService.Services.PatientIdentity;
using Microsoft.EntityFrameworkCore;

namespace Doccure.OrderService.Extensions;

public static class OrderServiceRegistration
{
    public static IServiceCollection AddOrderServiceExt(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDoccureJwtAuthentication(configuration);
        services.AddDoccureRabbitMq(configuration);
        services.AddDoccureRabbitMqHealthCheck(configuration);
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured for OrderService. " +
                "Use User Secrets for local development or environment variables in containers.");
        }

        services.AddDbContext<OrderContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddDoccureDbContextHealthCheck<OrderContext>("sqlserver");
        var patientServiceUrl = configuration["ServiceUrls:Patient"];
        if (!Uri.TryCreate(patientServiceUrl, UriKind.Absolute, out var patientServiceUri) ||
            (patientServiceUri.Scheme != Uri.UriSchemeHttp && patientServiceUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException("ServiceUrls:Patient must be a valid absolute HTTP(S) URL.");
        }

        services.AddHttpContextAccessor();
        services.AddHttpClient<ICurrentOrderPatientResolver, CurrentOrderPatientResolver>(client =>
        {
            client.BaseAddress = patientServiceUri;
        });

        services.AddHostedService<OrderOutboxDispatcherBackgroundService>();
        services.AddScoped<IOrderService, Services.OrderServices.OrderService>();
        services.AddScoped<IOrderDetailService, OrderDetailService>();
        services.AddScoped<InternalServiceKeyAuthorizationFilter>();
        return services;
    }
}
