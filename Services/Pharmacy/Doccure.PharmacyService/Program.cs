using Doccure.Shared.Errors;
using Doccure.PharmacyService.Extensions;
using Doccure.Observability;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseDoccureSerilog("Doccure.PharmacyService");
builder.Services.AddDoccureHealthChecks();

builder.Services.AddDoccureApiDefaults();
builder.Services.AddPharmacyServiceExt(builder.Configuration);
builder.Services.AddControllers();

var app = builder.Build();

await app.InitializeDatabaseAsync<Doccure.PharmacyService.Context.PharmacyContext>();

app.UseDoccureExceptionHandling();
app.UseDoccureRequestLogging();
app.UseDoccureHttpsRedirection(builder.Configuration);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapDoccureHealthChecks();

app.Run();
