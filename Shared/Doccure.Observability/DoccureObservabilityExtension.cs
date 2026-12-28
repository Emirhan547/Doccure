using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using Microsoft.Extensions.Configuration;
namespace Doccure.Observability;

public static class DoccureObservabilityExtensions
{
    public static IHostBuilder UseDoccureSerilog(
        this IHostBuilder hostBuilder,
        string serviceName)
    {
        return hostBuilder.UseSerilog((context, _, loggerConfiguration) =>
        {
            loggerConfiguration
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("ServiceName", serviceName)
                .WriteTo.Console();

            var seqUrl = context.Configuration["Serilog:SeqUrl"];

            if (!string.IsNullOrWhiteSpace(seqUrl) &&
                Uri.TryCreate(seqUrl, UriKind.Absolute, out var parsedSeqUri) &&
                (parsedSeqUri.Scheme == Uri.UriSchemeHttp ||
                 parsedSeqUri.Scheme == Uri.UriSchemeHttps))
            {
                loggerConfiguration.WriteTo.Seq(parsedSeqUri.ToString());
            }
        });
    }

    public static IServiceCollection AddDoccureHealthChecks(
        this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck(
                "self",
                () => HealthCheckResult.Healthy("The service process is running."),
                tags: ["live", "ready"]);

        return services;
    }

    public static IApplicationBuilder UseDoccureRequestLogging(
        this IApplicationBuilder app)
    {
        return app.UseSerilogRequestLogging(options =>
        {
            options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
            {
                diagnosticContext.Set(
                    "TraceId",
                    Activity.Current?.TraceId.ToString() ?? httpContext.TraceIdentifier);
                diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
                diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
            };
        });
    }
    public static IApplicationBuilder UseDoccureHttpsRedirection(
    this IApplicationBuilder app,
    IConfiguration configuration)
    {
        var configuredValue = configuration["HttpsRedirection:Enabled"];

        if (!bool.TryParse(configuredValue, out var enabled) || enabled)
        {
            app.UseHttpsRedirection();
        }

        return app;
    }

    public static IEndpointRouteBuilder MapDoccureHealthChecks(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHealthChecks(
            "/health/live",
            CreateHealthCheckOptions("live")).AllowAnonymous();

        endpoints.MapHealthChecks(
            "/health/ready",
            CreateHealthCheckOptions("ready")).AllowAnonymous();

        return endpoints;
    }

    // The Gateway uses Ocelot middleware, so its health endpoints are registered
    // as middleware before Ocelot rather than as MVC/minimal API endpoints.
    public static IApplicationBuilder UseDoccureHealthCheckMiddleware(
        this IApplicationBuilder app)
    {
        app.UseHealthChecks("/health/live", CreateHealthCheckOptions("live"));
        app.UseHealthChecks("/health/ready", CreateHealthCheckOptions("ready"));
        return app;
    }

    private static HealthCheckOptions CreateHealthCheckOptions(string tag)
    {
        return new HealthCheckOptions
        {
            Predicate = registration => registration.Tags.Contains(tag),
            ResponseWriter = WriteHealthCheckResponseAsync
        };
    }

    private static Task WriteHealthCheckResponseAsync(
        HttpContext context,
        HealthReport report)
    {
        context.Response.ContentType = "application/health+json";

        var payload = new
        {
            status = report.Status.ToString(),
            totalDurationMs = report.TotalDuration.TotalMilliseconds,
            checks = report.Entries.Select(entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                description = entry.Value.Description,
                durationMs = entry.Value.Duration.TotalMilliseconds
            })
        };

        return JsonSerializer.SerializeAsync(
            context.Response.Body,
            payload,
            cancellationToken: context.RequestAborted);
    }
}
