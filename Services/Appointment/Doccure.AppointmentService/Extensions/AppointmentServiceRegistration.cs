using Doccure.Observability;
using Doccure.Appointment.Infrastructure.Persistence;
using Doccure.Appointment.Application;
using Doccure.Appointment.Infrastructure;
using Doccure.Messaging;
using Doccure.Shared.Security;

namespace Doccure.AppointmentService.Extensions;

public static class AppointmentServiceRegistration
{
    public static IServiceCollection AddAppointmentService(this IServiceCollection services,IConfiguration configuration)
    {
        services.AddDoccureJwtAuthentication(configuration);
        services.AddAppointmentApplication();
        services.AddDoccureRabbitMq(configuration);
        services.AddAppointmentInfrastructure(configuration);
        services.AddDoccureDbContextHealthCheck<AppointmentDbContext>("sqlserver");
        services.AddDoccureRabbitMqHealthCheck(configuration);
        return services;
    }
}
