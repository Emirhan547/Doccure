using Doccure.AppointmentService.Extensions;
using Doccure.Shared.Errors;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// CQRS is validated inside the MediatR pipeline, so the MVC action filter is disabled here
// to avoid validating the same request twice.
builder.Services.AddDoccureApiDefaults(registerFluentValidationActionFilter: false);
builder.Services.AddAppointmentService(builder.Configuration);

var app = builder.Build();

app.UseDoccureExceptionHandling();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
