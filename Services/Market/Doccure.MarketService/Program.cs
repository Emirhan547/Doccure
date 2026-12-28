using Doccure.Shared.Errors;
using Doccure.MarketService.Extensions;
using Doccure.Observability;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseDoccureSerilog("Doccure.MarketService");
builder.Services.AddDoccureHealthChecks();

builder.Services.AddDoccureApiDefaults();
builder.Services.AddControllers();
builder.Services.AddMarketServiceExt(builder.Configuration);

var app = builder.Build();

await app.InitializeDatabaseAsync<Doccure.MarketService.Context.MarketContext>();

app.UseDoccureExceptionHandling();
app.UseDoccureRequestLogging();
app.UseDoccureHttpsRedirection(builder.Configuration);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapDoccureHealthChecks();

app.Run();
