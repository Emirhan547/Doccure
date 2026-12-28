using Doccure.Shared.Errors;
using Doccure.QueueService.Extensions;
using Doccure.QueueService.Hubs;
using Doccure.Observability;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseDoccureSerilog("Doccure.QueueService");
builder.Services.AddDoccureHealthChecks();

builder.Services.AddDoccureApiDefaults();
builder.Services.AddQueueServiceExt(builder.Configuration);
builder.Services.AddControllers();

var app = builder.Build();

await app.InitializeDatabaseAsync<Doccure.QueueService.Context.QueueContext>();

app.UseDoccureExceptionHandling();
app.UseDoccureRequestLogging();
app.UseDoccureHttpsRedirection(builder.Configuration);
app.UseCors("SignalRCorsPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapDoccureHealthChecks();
app.MapHub<QueueHub>("/queueHub");

app.Run();
