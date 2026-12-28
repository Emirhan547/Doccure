using Doccure.Observability;
using FluentValidation;
using Doccure.IdentityService.Context;
using Doccure.Shared.Security;
using Doccure.IdentityService.Entities;
using Doccure.IdentityService.Services.AuthServices;
using Doccure.IdentityService.Services.RoleServices;
using Doccure.IdentityService.Validators;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Doccure.IdentityService.Extensions;

public static class IdentityServiceRegistration
{
    public static void AddIdentityServiceExt(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<DoccureContext>(options =>options.UseSqlServer(configuration.GetConnectionString("SqlServer")));
        services.AddDoccureDbContextHealthCheck<DoccureContext>("sqlserver");

        services
            .AddIdentity<AppUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddEntityFrameworkStores<DoccureContext>()
            .AddDefaultTokenProviders();

        services.AddDoccureJwtAuthentication(configuration);
        services.AddValidatorsFromAssemblyContaining<LoginDtoValidator>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRoleService, RoleService>();
    }
}
