using Doccure.Shared.Errors;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDoccureApiDefaults();

builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot();

var app = builder.Build();

app.UseDoccureExceptionHandling();
app.UseHttpsRedirection();
await app.UseOcelot();

app.Run();
