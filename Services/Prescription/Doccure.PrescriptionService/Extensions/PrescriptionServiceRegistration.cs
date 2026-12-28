using Doccure.Observability;
using Doccure.PrescriptionService.Context;
using Doccure.Shared.Security;
using Doccure.PrescriptionService.Services.PrescriptionServices;
using Doccure.PrescriptionService.Services.PrescriptionAccess;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Doccure.PrescriptionService.Validators;

namespace Doccure.PrescriptionService.Extensions;

public static class PrescriptionServiceRegistration
{
    public static IServiceCollection AddPrescriptionServiceExt(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDoccureJwtAuthentication(configuration);
        services.AddDbContext<PrescriptionContext>(options =>
        options.UseSqlServer(configuration.GetConnectionString("SqlServer")));
        services.AddDoccureDbContextHealthCheck<PrescriptionContext>("sqlserver");
        var appointmentServiceUrl = configuration["ServiceUrls:Appointment"];
        var doctorServiceUrl = configuration["ServiceUrls:Doctor"];

        if (!Uri.TryCreate(appointmentServiceUrl, UriKind.Absolute, out var appointmentUri) ||
            (appointmentUri.Scheme != Uri.UriSchemeHttp && appointmentUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException("ServiceUrls:Appointment must be a valid absolute HTTP(S) URL.");
        }

        if (!Uri.TryCreate(doctorServiceUrl, UriKind.Absolute, out var doctorUri) ||
            (doctorUri.Scheme != Uri.UriSchemeHttp && doctorUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException("ServiceUrls:Doctor must be a valid absolute HTTP(S) URL.");
        }

        services.AddHttpClient("AppointmentService", client => client.BaseAddress = appointmentUri);
        services.AddHttpClient("DoctorService", client => client.BaseAddress = doctorUri);
        services.AddScoped<IPrescriptionAccessResolver, PrescriptionAccessResolver>();
        services.AddValidatorsFromAssemblyContaining<CreatePrescriptionDtoValidator>();
        services.AddScoped<IPrescriptionService, Services.PrescriptionServices.PrescriptionService>();
        return services;
    }
}
