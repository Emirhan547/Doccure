using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Doccure.Observability;

public static class DatabaseInitializationExtensions
{
    /// <summary>
    /// Applies an explicitly configured database initialization mode.
    /// EnsureCreated is intended only for fresh local/demo databases; production
    /// should use Migrate after checked-in migrations have been generated.
    /// </summary>
    public static async Task InitializeDatabaseAsync<TContext>(this WebApplication app)
        where TContext : DbContext
    {
        var mode = app.Configuration["DatabaseInitialization:Mode"] ?? "None";
        if (string.Equals(mode, "None", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        await using var scope = app.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<TContext>();
        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("DatabaseInitialization");

        if (string.Equals(mode, "EnsureCreated", StringComparison.OrdinalIgnoreCase))
        {
            var created = await context.Database.EnsureCreatedAsync();
            logger.LogInformation(
                "Database initialization for {DbContext}: EnsureCreated completed. DatabaseCreated={DatabaseCreated}",
                typeof(TContext).Name,
                created);
            return;
        }

        if (string.Equals(mode, "Migrate", StringComparison.OrdinalIgnoreCase))
        {
            await context.Database.MigrateAsync();
            logger.LogInformation(
                "Database migrations applied for {DbContext}.",
                typeof(TContext).Name);
            return;
        }

        throw new InvalidOperationException(
            $"Unsupported DatabaseInitialization:Mode '{mode}'. Supported values are None, EnsureCreated, Migrate.");
    }
}
