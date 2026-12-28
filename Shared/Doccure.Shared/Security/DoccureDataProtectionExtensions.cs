using System.Reflection;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection;

namespace Doccure.Shared.Security;

public static class DoccureDataProtectionExtensions
{
    public static IServiceCollection AddDoccureDataProtection(
        this IServiceCollection services,
        string? applicationName = null)
    {
        applicationName ??=
            Assembly.GetEntryAssembly()?.GetName().Name ?? "Doccure";

        var dataProtection = services
            .AddDataProtection()
            .SetApplicationName(applicationName);

        var keysPath = Environment.GetEnvironmentVariable(
            "DOCCURE_DATA_PROTECTION_KEYS_PATH");

        if (!string.IsNullOrWhiteSpace(keysPath))
        {
            Directory.CreateDirectory(keysPath);

            dataProtection.PersistKeysToFileSystem(
                new DirectoryInfo(keysPath));
        }

        return services;
    }
}