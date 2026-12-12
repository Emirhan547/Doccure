using Doccure.Shared.Errors;

using Doccure.QueueService.Extensions;
using Doccure.QueueService.Hubs;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDoccureApiDefaults();

// Add services to the container.

builder.Services.AddQueueServiceExt(builder.Configuration);

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseDoccureExceptionHandling();
app.UseHttpsRedirection();
app.UseCors("SignalRCorsPolicy");
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();
app.MapHub<QueueHub>("/queueHub");
app.Run();
