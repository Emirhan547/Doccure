using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Doccure.Shared.Security;

public static class DoccureAuthenticationExtensions
{
    public static IServiceCollection AddDoccureJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration,
        string? signalRHubPath = null)
    {
        var jwtSettings = configuration.GetSection("Jwt");
        var signingKey = jwtSettings["Key"];
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];

        if (string.IsNullOrWhiteSpace(signingKey) || Encoding.UTF8.GetByteCount(signingKey) < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Key is missing or shorter than 32 bytes. Configure it through User Secrets or environment variables.");
        }

        if (string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(audience))
        {
            throw new InvalidOperationException("Jwt:Issuer and Jwt:Audience must be configured.");
        }

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = issuer,
                    ValidateAudience = true,
                    ValidAudience = audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = ClaimTypes.NameIdentifier,
                    RoleClaimType = ClaimTypes.Role
                };

                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        await context.Response.WriteAsJsonAsync(new
                        {
                        type = "https://httpstatuses.com/401",
                        title = "Unauthorized",
                        status = StatusCodes.Status401Unauthorized,
                        detail = "A valid access token is required.",
                        traceId = context.HttpContext.TraceIdentifier
                        },
                        options: null,
                        contentType: "application/problem+json",
                        cancellationToken: context.HttpContext.RequestAborted);
                    },
                    OnForbidden = async context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        await context.Response.WriteAsJsonAsync(
    new
    {
        type = "https://httpstatuses.com/403",
        title = "Forbidden",
        status = StatusCodes.Status403Forbidden,
        detail = "You do not have permission to access this resource.",
        traceId = context.HttpContext.TraceIdentifier
    },
    options: null,
    contentType: "application/problem+json",
    cancellationToken: context.HttpContext.RequestAborted);
                    }
                };

                if (!string.IsNullOrWhiteSpace(signalRHubPath))
                {
                    options.Events.OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        if (!string.IsNullOrEmpty(accessToken) &&
                            context.HttpContext.Request.Path.StartsWithSegments(signalRHubPath))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    };
                }
            });

        services.AddAuthorization(options =>
        {
            // Secure by default: an endpoint must explicitly opt into anonymous access.
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();

            options.AddPolicy("AdminOnly", policy =>
                policy.RequireAuthenticatedUser().RequireRole("Admin"));

            options.AddPolicy("AdminOrDoctor", policy =>
                policy.RequireAuthenticatedUser().RequireRole("Admin", "Doctor"));
        });

        return services;
    }
}
