using Doccure.Shared.Errors;
using Doccure.IdentityService.Context;
using Doccure.IdentityService.Entities;
using Doccure.IdentityService.Extensions;
using Doccure.IdentityService.Services.AuthServices;
using Doccure.IdentityService.Services.RoleServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Doccure.Observability;
using Doccure.IdentityService.Services.RoleServices;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseDoccureSerilog("Doccure.IdentityService");
builder.Services.AddDoccureHealthChecks();
builder.Services.AddDoccureApiDefaults();
builder.Services.AddControllers();
builder.Services.AddIdentityServiceExt(builder.Configuration);

var app = builder.Build();

await app.InitializeDatabaseAsync<Doccure.IdentityService.Context.DoccureContext>();
await app.Services.SeedIdentityRolesAsync(app.Configuration);
app.UseDoccureExceptionHandling();
app.UseDoccureRequestLogging();
app.UseDoccureHttpsRedirection(builder.Configuration);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapDoccureHealthChecks();

app.Run();
