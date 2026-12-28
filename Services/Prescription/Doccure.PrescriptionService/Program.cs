using Doccure.Shared.Errors;
using Doccure.PrescriptionService.Extensions;
using Doccure.Observability;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseDoccureSerilog("Doccure.PrescriptionService");
builder.Services.AddDoccureHealthChecks();

builder.Services.AddDoccureApiDefaults();
builder.Services.AddPrescriptionServiceExt(builder.Configuration);
builder.Services.AddControllers();

var app = builder.Build();

await app.InitializeDatabaseAsync<Doccure.PrescriptionService.Context.PrescriptionContext>();

app.UseDoccureExceptionHandling();
app.UseDoccureRequestLogging();
app.UseDoccureHttpsRedirection(builder.Configuration);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapDoccureHealthChecks();

app.Run();
