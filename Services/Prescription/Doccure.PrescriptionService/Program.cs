using Doccure.Shared.Errors;


using Doccure.PrescriptionService.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDoccureApiDefaults();

builder.Services.AddPrescriptionServiceExt(builder.Configuration);

// Add services to the container.
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseDoccureExceptionHandling();
app.UseHttpsRedirection();
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
