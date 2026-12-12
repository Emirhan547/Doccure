using Doccure.MarketService.Context;
using Doccure.Shared.Security;
using Doccure.MarketService.Services.CartServices;
using Doccure.MarketService.Services.CheckoutServices;
using Doccure.MarketService.Services.ProductServices;
using Doccure.MarketService.Services.RedisServices;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace Doccure.MarketService.Extensions;

public static class MarketServiceRegistration
{
    public static IServiceCollection AddMarketServiceExt(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDoccureJwtAuthentication(configuration);

        var redisConnectionString = configuration["RedisSettings:ConnectionString"];
        if (string.IsNullOrWhiteSpace(redisConnectionString))
        {
            throw new InvalidOperationException("RedisSettings:ConnectionString configuration is missing.");
        }

        var orderServiceUrl = configuration["ServiceUrls:Order"];
        if (!Uri.TryCreate(orderServiceUrl, UriKind.Absolute, out var orderServiceUri))
        {
            throw new InvalidOperationException("ServiceUrls:Order must be a valid absolute URL.");
        }

        services.AddHttpContextAccessor();

        services.AddDbContext<MarketContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("SqlServer")));

        // ConnectionMultiplexer is thread-safe and should be shared by the application.
        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(redisConnectionString));
        services.AddSingleton<IRedisService, RedisService>();

        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICartService, CartService>();
        services.AddHttpClient<ICheckoutService, CheckoutService>(client =>
        {
            client.BaseAddress = orderServiceUri;
        });

        return services;
    }
}
