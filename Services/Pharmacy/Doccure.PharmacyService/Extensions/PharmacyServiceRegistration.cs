using Doccure.Observability;
using Doccure.PharmacyService.Context;
using Doccure.Shared.Security;
using Doccure.PharmacyService.Services.MedicineServices;
using Microsoft.EntityFrameworkCore;

namespace Doccure.PharmacyService.Extensions;

public static class PharmacyServiceRegistration
{
    public static IServiceCollection AddPharmacyServiceExt(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDoccureJwtAuthentication(configuration);
        services.AddDbContext<PharmacyContext>(options => options.UseSqlServer(
            configuration.GetConnectionString("DefaultConnection")));
        services.AddDoccureDbContextHealthCheck<PharmacyContext>("sqlserver");
        services.AddScoped<IMedicineService, MedicineService>();

        return services;
    }
}
