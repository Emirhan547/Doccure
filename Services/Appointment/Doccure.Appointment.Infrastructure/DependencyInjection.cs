using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Infrastructure.Persistence;
using Doccure.Appointment.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Doccure.Appointment.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAppointmentInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SqlServer");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'SqlServer' is not configured for AppointmentService.");
        }

        services.AddDbContext<AppointmentDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IAppointmentDetailRepository, AppointmentDetailRepository>();

        return services;
    }
}
