using Doccure.Shared.Errors;
using Doccure.MarketService.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDoccureApiDefaults();

builder.Services.AddControllers();
builder.Services.AddMarketServiceExt(builder.Configuration);

var app = builder.Build();

app.UseDoccureExceptionHandling();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
