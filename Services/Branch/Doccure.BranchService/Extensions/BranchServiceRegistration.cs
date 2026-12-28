using Doccure.Observability;
using Doccure.BranchService.Services;
using Doccure.Shared.Security;
using Doccure.Caching;
using Doccure.BranchService.Settings;
using Microsoft.Extensions.Options;

namespace Doccure.BranchService.Extensions;

public static class BranchServiceRegistration
{
    public static void AddBranchServiceExt(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDoccureJwtAuthentication(configuration);
        services.AddDoccureRedisCache(configuration);
        services.AddDoccureMongoHealthCheck(configuration);
        services.AddDoccureRedisHealthCheck();

        services.Configure<DatabaseSettings>(configuration.GetSection("DatabaseSettingsKey"));
        services.AddSingleton<IDatabaseSettings>(serviceProvider =>serviceProvider.GetRequiredService<IOptions<DatabaseSettings>>().Value);

        services.AddScoped<IBranchService, Services.BranchService>();
        services.AddEndpointsApiExplorer();
    }
}
