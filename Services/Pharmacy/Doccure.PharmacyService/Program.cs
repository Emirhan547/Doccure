using Doccure.Shared.Errors;

using Doccure.PharmacyService.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDoccureApiDefaults();

// Add services to the container.
builder.Services.AddPharmacyServiceExt(builder.Configuration);

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseDoccureExceptionHandling();
app.UseHttpsRedirection();
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
