using Doccure.Appointment.Application.Abstractions.Doctors;
using Doccure.Appointment.Application.Abstractions.Messaging;
using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Application.Abstractions.Patients;
using Doccure.Appointment.Infrastructure.Persistence;
using Doccure.Appointment.Infrastructure.Persistence.Repositories;
using Doccure.Appointment.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Doccure.Appointment.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAppointmentInfrastructure(this IServiceCollection services,IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SqlServer");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'SqlServer' is not configured for AppointmentService.");
        }

        var doctorServiceUrl = configuration["ServiceUrls:Doctor"];
        if (!Uri.TryCreate(doctorServiceUrl, UriKind.Absolute, out var doctorServiceUri) ||
            (doctorServiceUri.Scheme != Uri.UriSchemeHttp &&doctorServiceUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException("ServiceUrls:Doctor must be a valid absolute HTTP(S) URL for AppointmentService.");
        }
        services.AddDbContext<AppointmentDbContext>(options =>options.UseSqlServer(connectionString));

        var patientServiceUrl = configuration["ServiceUrls:Patient"];
        if (!Uri.TryCreate(patientServiceUrl, UriKind.Absolute, out var patientServiceUri) ||
            (patientServiceUri.Scheme != Uri.UriSchemeHttp &&patientServiceUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException("ServiceUrls:Patient must be a valid absolute HTTP(S) URL for AppointmentService.");
        }
        services.AddHttpClient<IAppointmentDoctorDirectory, AppointmentDoctorDirectory>(client =>
        {
            client.BaseAddress = doctorServiceUri;
        });
        services.AddHttpClient<IAppointmentPatientDirectory, AppointmentPatientDirectory>(client =>
        {
            client.BaseAddress = patientServiceUri;
        });
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IAppointmentDetailRepository, AppointmentDetailRepository>();
        services.AddScoped<IUnitOfWork, AppointmentUnitOfWork>();
        services.AddScoped<IOutboxWriter, OutboxWriter>();
        services.AddHostedService<OutboxDispatcherBackgroundService>();

        return services;
    }
}
