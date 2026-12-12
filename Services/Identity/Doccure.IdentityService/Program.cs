using Doccure.Shared.Errors;
using Doccure.IdentityService.Context;
using Doccure.IdentityService.Entities;
using Doccure.IdentityService.Extensions;
using Doccure.IdentityService.Services.AuthServices;
using Doccure.IdentityService.Services.RoleServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDoccureApiDefaults();

// Add services to the container.

builder.Services.AddControllers();


builder.Services.AddIdentityServiceExt(builder.Configuration);
var app = builder.Build();

await app.Services.SeedIdentityRolesAsync(app.Configuration);

// Configure the HTTP request pipeline.

app.UseDoccureExceptionHandling();
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
