using Doccure.Shared.Errors;
using Doccure.BranchService.Extensions;
using Doccure.BranchService.Seed;
using Doccure.Observability;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseDoccureSerilog("Doccure.BranchService");
builder.Services.AddDoccureHealthChecks();

builder.Services.AddDoccureApiDefaults();
builder.Services.AddBranchServiceExt(builder.Configuration);
builder.Services.AddControllers();

var app = builder.Build();

await app.Services.SeedBranchDataAsync(app.Configuration);

app.UseDoccureExceptionHandling();
app.UseDoccureRequestLogging();
app.UseDoccureHttpsRedirection(builder.Configuration);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapDoccureHealthChecks();

app.Run();
