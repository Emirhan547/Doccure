using Doccure.Shared.Errors;
using Doccure.OrderService.Extensions;
using Doccure.Observability;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseDoccureSerilog("Doccure.OrderService");
builder.Services.AddDoccureHealthChecks();

builder.Services.AddDoccureApiDefaults();
builder.Services.AddControllers();
builder.Services.AddOrderServiceExt(builder.Configuration);

var app = builder.Build();

await app.InitializeDatabaseAsync<Doccure.OrderService.Context.OrderContext>();

app.UseDoccureExceptionHandling();
app.UseDoccureRequestLogging();
app.UseDoccureHttpsRedirection(builder.Configuration);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapDoccureHealthChecks();

app.Run();
