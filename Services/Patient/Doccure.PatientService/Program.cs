using Doccure.Shared.Errors;
using Doccure.PatientService.Extensions;
using Doccure.PatientService.Seed;
using Doccure.Observability;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseDoccureSerilog("Doccure.PatientService");
builder.Services.AddDoccureHealthChecks();

builder.Services.AddDoccureApiDefaults();
builder.Services.AddControllers();
builder.Services.AddPatientServiceExt(builder.Configuration);

var app = builder.Build();

await app.InitializeDatabaseAsync<Doccure.PatientService.Context.PatientContext>();
await app.Services.SeedPatientProfilesAsync(app.Configuration);

app.UseDoccureExceptionHandling();
app.UseDoccureRequestLogging();
app.UseDoccureHttpsRedirection(builder.Configuration);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapDoccureHealthChecks();

app.Run();
