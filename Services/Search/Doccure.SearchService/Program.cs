using Doccure.Shared.Errors;
using Doccure.SearchService.Extensions;
using Doccure.SearchService.Seed;
using Doccure.Observability;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseDoccureSerilog("Doccure.SearchService");
builder.Services.AddDoccureHealthChecks();

builder.Services.AddDoccureApiDefaults();
builder.Services.AddSearchServiceExt(builder.Configuration);
builder.Services.AddControllers();

var app = builder.Build();

await app.InitializeDatabaseAsync<Doccure.SearchService.Context.SearchDbContext>();
await app.Services.SeedDoctorSearchDataAsync(app.Configuration);

app.UseDoccureExceptionHandling();
app.UseDoccureRequestLogging();
app.UseDoccureHttpsRedirection(builder.Configuration);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapDoccureHealthChecks();

app.Run();
