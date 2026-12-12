using Doccure.DoctorService.Services.DoctorServices;
using Doccure.Shared.Security;
using Doccure.DoctorService.Settings;
using Microsoft.Extensions.Options;

namespace Doccure.DoctorService.Extensions;

public static class DoctorServiceRegistration
{
    public static void AddDoctorServiceExt(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDoccureJwtAuthentication(configuration);
        var branchServiceUrl = configuration["ServiceUrls:Branch"];
        if (!Uri.TryCreate(branchServiceUrl, UriKind.Absolute, out var branchServiceUri))
        {
            throw new InvalidOperationException("ServiceUrls:Branch must be a valid absolute URL.");
        }

        services.AddHttpContextAccessor();

        services.Configure<DatabaseSettings>(configuration.GetSection("DatabaseSettingsKey"));
        services.AddSingleton<IDatabaseSettings>(serviceProvider =>
            serviceProvider.GetRequiredService<IOptions<DatabaseSettings>>().Value);

        services.AddHttpClient<IDoctorService, Services.DoctorServices.DoctorService>(client =>
        {
            client.BaseAddress = branchServiceUri;
        });
    }
}
