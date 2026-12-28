using Doccure.Observability;
using Doccure.Shared.Errors;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseDoccureSerilog("Doccure.Gateway");
builder.Services.AddDoccureHealthChecks();
builder.Services.AddDoccureApiDefaults();

var ocelotConfigFile = builder.Configuration["Ocelot:ConfigFile"] ?? "ocelot.json";
builder.Configuration.AddJsonFile(ocelotConfigFile, optional: false, reloadOnChange: true);
builder.Services.AddOcelot();

var app = builder.Build();
app.UseDoccureExceptionHandling();
app.UseDoccureRequestLogging();
app.UseDoccureRateLimiting();
app.UseDoccureHealthCheckMiddleware();
app.UseDoccureHttpsRedirection(builder.Configuration);
await app.UseOcelot();
app.Run();
