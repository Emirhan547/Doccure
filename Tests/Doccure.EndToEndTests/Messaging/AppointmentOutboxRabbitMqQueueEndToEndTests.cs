using Doccure.Appointment.Application;
using Doccure.Appointment.Application.Abstractions.Doctors;
using Doccure.Appointment.Application.Abstractions.Messaging;
using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Application.Features.Appointments.Commands.CreateAppointment;
using Doccure.Appointment.Infrastructure.Persistence;
using Doccure.Appointment.Infrastructure.Persistence.Repositories;
using Doccure.Contracts.Appointments;
using Doccure.QueueService.Consumers;
using Doccure.QueueService.Context;
using Doccure.QueueService.Hubs;
using Doccure.QueueService.Services;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NSubstitute;
using Testcontainers.MsSql;
using Testcontainers.RabbitMq;
using Xunit;

namespace Doccure.EndToEndTests.Messaging;

/// <summary>
/// Exercises the real application handler, SQL Server outbox dispatcher,
/// RabbitMQ transport, QueueService consumer, Queue database and SignalR notification boundary.
/// </summary>
public sealed class AppointmentOutboxRabbitMqQueueEndToEndTests : IAsyncLifetime
{
    private const string SqlPassword = "D0ccure!Integration#2026";
    private const string RabbitUsername = "doccure-integration";
    private const string RabbitPassword = "integration-password";

    private readonly MsSqlContainer _sqlContainer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-CU14-ubuntu-22.04")
        .WithPassword(SqlPassword)
        .Build();

    private readonly RabbitMqContainer _rabbitMqContainer = new RabbitMqBuilder()
        .WithUsername(RabbitUsername)
        .WithPassword(RabbitPassword)
        .Build();

    private IHost? _host;
    private IClientProxy? _clientProxy;
    private IHubClients? _hubClients;

    public async ValueTask InitializeAsync()
    {
        await Task.WhenAll(
            _sqlContainer.StartAsync(),
            _rabbitMqContainer.StartAsync());

        var appointmentConnectionString = CreateDatabaseConnectionString(
            _sqlContainer.GetConnectionString(),
            "DoccureAppointmentE2ETests");

        var queueConnectionString = CreateDatabaseConnectionString(
            _sqlContainer.GetConnectionString(),
            "DoccureQueueE2ETests");

        var rabbitMqUri = new Uri(_rabbitMqContainer.GetConnectionString());
        var doctorDirectory = Substitute.For<IAppointmentDoctorDirectory>();
        doctorDirectory
            .GetDoctorAppointmentDetailsAsync("doctor-42", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<DoctorAppointmentDetails?>(
                new DoctorAppointmentDetails("doctor-42", "branch-7", 325m)));

        var hubContext = CreateSignalRHubContext();

        _host = Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {
                services.AddLogging();
                services.AddAppointmentApplication();

                services.AddDbContext<AppointmentDbContext>(options =>
                    options.UseSqlServer(appointmentConnectionString));
                services.AddDbContext<QueueContext>(options =>
                    options.UseSqlServer(queueConnectionString));

                services.AddScoped<IAppointmentRepository, AppointmentRepository>();
                services.AddScoped<IAppointmentDetailRepository, AppointmentDetailRepository>();
                services.AddScoped<IUnitOfWork, AppointmentUnitOfWork>();
                services.AddScoped<IOutboxWriter, OutboxWriter>();
                services.AddSingleton(doctorDirectory);
                services.AddSingleton<IHubContext<QueueHub>>(hubContext);
                services.AddScoped<AppointmentEventProcessor>();
                services.AddOptions<MassTransitHostOptions>()
                    .Configure(options =>
                    {
                        options.WaitUntilStarted = true;
                        options.StartTimeout = TimeSpan.FromSeconds(30);
                    });

                services.AddMassTransit(registration =>
                {
                    registration.AddConsumer<AppointmentCreatedConsumer>();
                    registration.UsingRabbitMq((context, bus) =>
                    {
                        bus.Host(
                            rabbitMqUri.Host,
                            checked((ushort)rabbitMqUri.Port),
                            "/",
                            host =>
                            {
                                host.Username(RabbitUsername);
                                host.Password(RabbitPassword);
                            });

                        bus.ReceiveEndpoint(
                            $"appointment-created-e2e-{Guid.NewGuid():N}",
                            endpoint => endpoint.ConfigureConsumer<AppointmentCreatedConsumer>(context));
                    });
                });

                // Start the bus before the outbox dispatcher begins publishing.
                services.AddHostedService<OutboxDispatcherBackgroundService>();
            })
            .Build();

        // Create each service's schema in its own database before starting hosted services.
        await using (var scope = _host.Services.CreateAsyncScope())
        {
            var appointmentContext = scope.ServiceProvider
                .GetRequiredService<AppointmentDbContext>();
            var queueContext = scope.ServiceProvider
                .GetRequiredService<QueueContext>();

            await appointmentContext.Database.EnsureCreatedAsync();
            await queueContext.Database.EnsureCreatedAsync();
        }

        await _host.StartAsync();
    }

    [Fact]
    public async Task CreateAppointment_ShouldCommitOutbox_PublishToRabbitMq_AndCreateQueueProjection()
    {
        Assert.NotNull(_host);
        Assert.NotNull(_clientProxy);
        Assert.NotNull(_hubClients);

        const string doctorId = "doctor-42";
        const string patientId = "patient-18";
        const string branchId = "branch-7";
        var appointmentDate = DateTime.UtcNow.AddDays(4);

        int appointmentId;
        await using (var scope = _host.Services.CreateAsyncScope())
        {
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();
            appointmentId = await sender.Send(
                new CreateAppointmentCommand(
                    doctorId,
                    patientId,
                    appointmentDate));
        }

        await WaitUntilAsync(async () =>
        {
            await using var scope = _host.Services.CreateAsyncScope();
            var appointmentContext = scope.ServiceProvider
                .GetRequiredService<AppointmentDbContext>();
            var queueContext = scope.ServiceProvider
                .GetRequiredService<QueueContext>();

            var outboxProcessed = await appointmentContext.OutboxMessages
                .AnyAsync(message =>
                    message.ProcessedOnUtc != null &&
                    message.EventType == typeof(AppointmentCreatedIntegrationEvent).FullName);

            var projectionCreated = await queueContext.ScheduledAppointments
                .AnyAsync(appointment =>
                    appointment.AppointmentId == appointmentId &&
                    appointment.NotificationSentAtUtc != null);

            return outboxProcessed && projectionCreated;
        }, TimeSpan.FromSeconds(45));

        await using (var scope = _host.Services.CreateAsyncScope())
        {
            var appointmentContext = scope.ServiceProvider
                .GetRequiredService<AppointmentDbContext>();
            var queueContext = scope.ServiceProvider
                .GetRequiredService<QueueContext>();

            var persistedAppointment = await appointmentContext.Appointments
                .SingleAsync(appointment => appointment.AppointmentId == appointmentId);
            var projection = await queueContext.ScheduledAppointments
                .SingleAsync(appointment => appointment.AppointmentId == appointmentId);
            var outboxMessage = await appointmentContext.OutboxMessages
                .SingleAsync(message => message.EventType == typeof(AppointmentCreatedIntegrationEvent).FullName);

            Assert.Equal(branchId, persistedAppointment.BranchId);
            Assert.Equal(patientId, projection.PatientId);
            Assert.Equal(doctorId, projection.DoctorId);
            Assert.Equal(branchId, projection.BranchId);
            Assert.Equal(appointmentDate, projection.AppointmentDate);
            Assert.NotNull(projection.NotificationSentAtUtc);
            Assert.NotNull(outboxMessage.ProcessedOnUtc);
            Assert.Equal(0, outboxMessage.RetryCount);
        }

        // Three targeted AppointmentCreated notifications (doctor, patient, admin)
        // and one branch-specific event should be sent; Clients.All is not used.
        await _clientProxy.Received(3).SendCoreAsync(
            "AppointmentCreated",
            Arg.Any<object?[]>(),
            Arg.Any<CancellationToken>());

        await _clientProxy.Received(1).SendCoreAsync(
            "BranchAppointmentCreated",
            Arg.Any<object?[]>(),
            Arg.Any<CancellationToken>());

        _hubClients.Received(1).Group(QueueHubGroups.Doctor(doctorId));
        _hubClients.Received(1).Group(QueueHubGroups.Patient(patientId));
        _hubClients.Received(1).Group(QueueHubGroups.Branch(branchId));
        _hubClients.Received(1).Group(QueueHubGroups.Admins);
    }

    public async ValueTask DisposeAsync()
    {
        if (_host is not null)
        {
            await _host.StopAsync();
            _host.Dispose();
        }

        await _rabbitMqContainer.DisposeAsync();
        await _sqlContainer.DisposeAsync();
    }

    private IHubContext<QueueHub> CreateSignalRHubContext()
    {
        _clientProxy = Substitute.For<IClientProxy>();
        _clientProxy
            .SendCoreAsync(
                Arg.Any<string>(),
                Arg.Any<object?[]>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        _hubClients = Substitute.For<IHubClients>();
        _hubClients.Group(Arg.Any<string>()).Returns(_clientProxy);

        var hubContext = Substitute.For<IHubContext<QueueHub>>();
        hubContext.Clients.Returns(_hubClients);
        return hubContext;
    }

    private static string CreateDatabaseConnectionString(
        string baseConnectionString,
        string databaseName)
    {
        var builder = new SqlConnectionStringBuilder(baseConnectionString)
        {
            InitialCatalog = databaseName,
            TrustServerCertificate = true,
            ConnectTimeout = 30
        };

        return builder.ConnectionString;
    }

    private static async Task WaitUntilAsync(
        Func<Task<bool>> condition,
        TimeSpan timeout)
    {
        var timeoutAt = DateTime.UtcNow.Add(timeout);

        while (DateTime.UtcNow < timeoutAt)
        {
            if (await condition())
            {
                return;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(250));
        }

        throw new TimeoutException(
            $"The appointment event flow did not complete within {timeout.TotalSeconds:N0} seconds.");
    }
}
