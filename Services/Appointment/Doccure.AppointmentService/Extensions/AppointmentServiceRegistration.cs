using Doccure.Appointment.Application;
using Doccure.Appointment.Infrastructure;
using Doccure.Shared.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Doccure.AppointmentService.Extensions;

public static class AppointmentServiceRegistration
{
    public static IServiceCollection AddAppointmentService(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDoccureJwtAuthentication(configuration);
        services.AddAppointmentApplication();
        services.AddAppointmentInfrastructure(configuration);

        return services;
    }
}
