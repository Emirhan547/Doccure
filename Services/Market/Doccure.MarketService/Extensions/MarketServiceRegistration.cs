using Doccure.Observability;
using Doccure.Messaging;
using Doccure.MarketService.Consumers;
using Doccure.MarketService.Context;
using Doccure.Shared.Security;
using Doccure.Caching;
using Doccure.MarketService.Services.CartServices;
using Doccure.MarketService.Services.CheckoutServices;
using Doccure.MarketService.Services.ProductServices;
using Doccure.MarketService.Services.RedisServices;
using Doccure.MarketService.Services.PatientIdentity;
using Microsoft.EntityFrameworkCore;

namespace Doccure.MarketService.Extensions;

public static class MarketServiceRegistration
{
    public static IServiceCollection AddMarketServiceExt(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDoccureJwtAuthentication(configuration);
        services.AddDoccureRedisCache(configuration);
        services.AddDoccureRabbitMq(
            configuration,
            registration => registration.AddConsumer<OrderPlacedIntegrationEventConsumer>());
        services.AddDoccureRabbitMqHealthCheck(configuration);

        var orderServiceUrl = configuration["ServiceUrls:Order"];
        if (!Uri.TryCreate(orderServiceUrl, UriKind.Absolute, out var orderServiceUri))
        {
            throw new InvalidOperationException("ServiceUrls:Order must be a valid absolute URL.");
        }

        var patientServiceUrl = configuration["ServiceUrls:Patient"];
        if (!Uri.TryCreate(patientServiceUrl, UriKind.Absolute, out var patientServiceUri))
        {
            throw new InvalidOperationException("ServiceUrls:Patient must be a valid absolute URL.");
        }

        services.AddHttpContextAccessor();
        services.AddDbContext<MarketContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("SqlServer")));
        services.AddDoccureDbContextHealthCheck<MarketContext>("sqlserver");
        services.AddDoccureRedisHealthCheck();

        // Doccure.Caching registers the shared singleton ConnectionMultiplexer.
        // The legacy cart service reuses that same connection.
        services.AddSingleton<IRedisService, RedisService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICartService, CartService>();

        services.AddHttpClient<ICheckoutService, CheckoutService>(client =>
        {
            client.BaseAddress = orderServiceUri;
        });
        services.AddHttpClient<ICurrentPatientResolver, CurrentPatientResolver>(client =>
        {
            client.BaseAddress = patientServiceUri;
        });

        return services;
    }
}
