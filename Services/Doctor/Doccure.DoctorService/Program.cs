using Doccure.Shared.Errors;
using Doccure.DoctorService.Extensions;
using Doccure.DoctorService.Seed;
using Doccure.Observability;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseDoccureSerilog("Doccure.DoctorService");
builder.Services.AddDoccureHealthChecks();

builder.Services.AddDoccureApiDefaults();
builder.Services.AddDoctorServiceExt(builder.Configuration);
builder.Services.AddControllers();

var app = builder.Build();

await app.Services.SeedDoctorDataAsync(app.Configuration);

app.UseDoccureExceptionHandling();
app.UseDoccureRequestLogging();
app.UseDoccureHttpsRedirection(builder.Configuration);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapDoccureHealthChecks();

app.Run();
