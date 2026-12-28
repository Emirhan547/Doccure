using Doccure.Observability;
using Doccure.PatientService.Context;
using Doccure.Shared.Security;
using Doccure.PatientService.Services.PatientServices;
using Microsoft.EntityFrameworkCore;

namespace Doccure.PatientService.Extensions;

public static class PatientServiceRegistration
{
    public static void AddPatientServiceExt(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDoccureJwtAuthentication(configuration);
        services.AddDbContext<PatientContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("SqlServer")));
        services.AddDoccureDbContextHealthCheck<PatientContext>("sqlserver");

        services.AddScoped<IPatientService, Services.PatientServices.PatientService>();
        services.AddHttpContextAccessor();

        AddServiceClient(services, configuration, "IdentityService", "ServiceUrls:Identity");
        AddServiceClient(services, configuration, "AppointmentService", "ServiceUrls:Appointment");
        AddServiceClient(services, configuration, "DoctorService", "ServiceUrls:Doctor");
    }

    private static void AddServiceClient(
        IServiceCollection services,
        IConfiguration configuration,
        string clientName,
        string configurationKey)
    {
        var serviceUrl = configuration[configurationKey];
        if (!Uri.TryCreate(serviceUrl, UriKind.Absolute, out var serviceUri))
        {
            throw new InvalidOperationException($"{configurationKey} must be a valid absolute URL.");
        }

        services.AddHttpClient(clientName, client => client.BaseAddress = serviceUri);
    }
}
