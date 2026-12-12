using Doccure.PrescriptionService.Context;
using Doccure.Shared.Security;
using Doccure.PrescriptionService.Services.PrescriptionServices;
using Microsoft.EntityFrameworkCore;

namespace Doccure.PrescriptionService.Extensions;

public static class PrescriptionServiceRegistration
{
    public static IServiceCollection AddPrescriptionServiceExt(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDoccureJwtAuthentication(configuration);
        services.AddDbContext<PrescriptionContext>(options =>
        options.UseSqlServer(configuration.GetConnectionString("SqlServer")));
        services.AddScoped<IPrescriptionService, Services.PrescriptionServices.PrescriptionService>();
        return services;
    }
}
