using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.DependencyInjection;
using Doccure.Shared.Security;
namespace Doccure.Shared.Errors;

public static class DoccureApiDefaultsExtensions
{
    public static IServiceCollection AddDoccureApiDefaults(
        this IServiceCollection services,
        bool registerFluentValidationActionFilter = true)
    {
        services.AddDoccureDataProtection();
        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
            };
        });

        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // Apply the limiter at the public Gateway edge. Auth endpoints get a stricter
            // window, while other API traffic has a separate per-IP window.
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
            {
                var path = httpContext.Request.Path;
                var isAuthenticationEndpoint =
                    path.StartsWithSegments("/api/logins") ||
                    path.StartsWithSegments("/api/registers");
                var clientIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown-client";
                var bucket = isAuthenticationEndpoint ? "auth" : "api";

                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: $"{clientIp}:{bucket}",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = isAuthenticationEndpoint ? 10 : 120,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
            });

            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.ContentType = "application/problem+json";
                var problem = new ProblemDetails
                {
                    Type = "https://httpstatuses.com/429",
                    Title = "Too many requests",
                    Status = StatusCodes.Status429TooManyRequests,
                    Detail = "The request limit has been reached. Please try again later."
                };
                problem.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
                await context.HttpContext.Response.WriteAsJsonAsync(
                    problem,
                    options: null,
                    contentType: "application/problem+json",
                    cancellationToken: cancellationToken);
            };
        });

        if (registerFluentValidationActionFilter)
        {
            services.AddScoped<FluentValidationActionFilter>();
            services.Configure<MvcOptions>(options =>
                options.Filters.AddService<FluentValidationActionFilter>());
        }

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var problemDetails = new ValidationProblemDetails(context.ModelState)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "One or more validation errors occurred.",
                    Instance = context.HttpContext.Request.Path
                };
                problemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;

                return new BadRequestObjectResult(problemDetails);
            };
        });

        return services;
    }

    public static IApplicationBuilder UseDoccureExceptionHandling(this IApplicationBuilder app)
    {
        return app.UseExceptionHandler();
    }

    public static IApplicationBuilder UseDoccureRateLimiting(this IApplicationBuilder app)
    {
        return app.UseRateLimiter();
    }

    private static string GetClientIp(HttpContext context) =>
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown-client";
}
