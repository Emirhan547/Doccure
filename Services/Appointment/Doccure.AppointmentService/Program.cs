using Doccure.AppointmentService.Extensions;
using Doccure.Shared.Errors;
using Doccure.Observability;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseDoccureSerilog("Doccure.AppointmentService");
builder.Services.AddDoccureHealthChecks();

builder.Services.AddControllers();

builder.Services.AddDoccureApiDefaults(registerFluentValidationActionFilter: false);
builder.Services.AddAppointmentService(builder.Configuration);

var app = builder.Build();

await app.InitializeDatabaseAsync<Doccure.Appointment.Infrastructure.Persistence.AppointmentDbContext>();

app.UseDoccureExceptionHandling();
app.UseDoccureRequestLogging();
app.UseDoccureHttpsRedirection(builder.Configuration);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapDoccureHealthChecks();

app.Run();
