using Doccure.PatientService.Context;
using Doccure.PatientService.Entities;
using Microsoft.EntityFrameworkCore;

namespace Doccure.PatientService.Seed;

public static class PatientDemoDataSeeder
{
    private sealed record DemoPatientProfile(
        string AppUserId,
        string DemoIdentityCode,
        string InsuranceType,
        int DaysSinceRegistration);

    // Keep these IDs in sync with IdentityDataSeeder.DemoPatients and the SQL demo manifest.
    private static readonly DemoPatientProfile[] Profiles =
    [
        new("a1000000-0000-4000-8000-000000000001", "DEMO-PT-0001", "SGK", 210),
        new("a1000000-0000-4000-8000-000000000002", "DEMO-PT-0002", "Tamamlayıcı Sağlık", 185),
        new("a1000000-0000-4000-8000-000000000003", "DEMO-PT-0003", "SGK", 160),
        new("a1000000-0000-4000-8000-000000000004", "DEMO-PT-0004", "Özel Sağlık", 145),
        new("a1000000-0000-4000-8000-000000000005", "DEMO-PT-0005", "SGK", 130),
        new("a1000000-0000-4000-8000-000000000006", "DEMO-PT-0006", "SGK", 115),
        new("a1000000-0000-4000-8000-000000000007", "DEMO-PT-0007", "Tamamlayıcı Sağlık", 100),
        new("a1000000-0000-4000-8000-000000000008", "DEMO-PT-0008", "SGK", 90),
        new("a1000000-0000-4000-8000-000000000009", "DEMO-PT-0009", "Özel Sağlık", 80),
        new("a1000000-0000-4000-8000-000000000010", "DEMO-PT-0010", "SGK", 70),
        new("a1000000-0000-4000-8000-000000000011", "DEMO-PT-0011", "Tamamlayıcı Sağlık", 60),
        new("a1000000-0000-4000-8000-000000000012", "DEMO-PT-0012", "SGK", 50),
        new("a1000000-0000-4000-8000-000000000013", "DEMO-PT-0013", "Özel Sağlık", 40),
        new("a1000000-0000-4000-8000-000000000014", "DEMO-PT-0014", "SGK", 30),
        new("a1000000-0000-4000-8000-000000000015", "DEMO-PT-0015", "Tamamlayıcı Sağlık", 20)
    ];

    public static async Task SeedPatientProfilesAsync(
        this IServiceProvider services,
        IConfiguration configuration)
    {
        if (!configuration.GetValue<bool>("DemoData:SeedEnabled"))
        {
            return;
        }

        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PatientContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("PatientDemoDataSeeder");

        var appUserIds = Profiles.Select(x => x.AppUserId).ToArray();
        var existingIds = await context.Patients
            .AsNoTracking()
            .Where(x => appUserIds.Contains(x.AppUserId))
            .Select(x => x.AppUserId)
            .ToListAsync();

        var existingSet = existingIds.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var now = GetIstanbulNow();
        var missingProfiles = Profiles
            .Where(x => !existingSet.Contains(x.AppUserId))
            .Select(profile => new Patient
            {
                AppUserId = profile.AppUserId,
                // This is an explicitly synthetic demo reference, not a Turkish national ID.
                TcKimlikNo = profile.DemoIdentityCode,
                InsuranceType = profile.InsuranceType,
                CreatedDate = now.AddDays(-profile.DaysSinceRegistration),
                Status = true
            })
            .ToArray();

        if (missingProfiles.Length > 0)
        {
            await context.Patients.AddRangeAsync(missingProfiles);
            await context.SaveChangesAsync();
        }

        logger.LogInformation(
            "Patient demo seed completed. Inserted {InsertedCount} profiles; {ExistingCount} existing profiles were preserved.",
            missingProfiles.Length,
            Profiles.Length - missingProfiles.Length);
    }

    private static DateTime GetIstanbulNow()
    {
        TimeZoneInfo timeZone;
        try
        {
            timeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
        }
        catch (TimeZoneNotFoundException)
        {
            timeZone = TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time");
        }

        return TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, timeZone).DateTime;
    }
}
