using Doccure.Shared.Errors;
using Doccure.ReviewService.Extensions;
using Doccure.Observability;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseDoccureSerilog("Doccure.ReviewService");
builder.Services.AddDoccureHealthChecks();

builder.Services.AddDoccureApiDefaults();
builder.Services.AddReviewServiceExt(builder.Configuration);
builder.Services.AddControllers();

var app = builder.Build();

app.UseDoccureExceptionHandling();
app.UseDoccureRequestLogging();
app.UseDoccureHttpsRedirection(builder.Configuration);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapDoccureHealthChecks();

app.Run();
