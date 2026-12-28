using Doccure.BranchService.Entities;
using Doccure.BranchService.Settings;
using Doccure.Caching;
using MongoDB.Driver;

namespace Doccure.BranchService.Seed;

public static class BranchDataSeeder
{
    private const string AllBranchesCacheKey = "branches:all:v1";

    private static readonly Branch[] DemoBranches =
    [
        new()
        {
            BranchId = "65A000000000000000000001",
            BranchName = "Doccure Şişli Hastanesi",
            BranchCode = "DOC-IST-SISLI",
            Description = "Halaskargazi Mahallesi, Şişli / İstanbul. Kardiyoloji, nöroloji, dahiliye ve kulak burun boğaz poliklinikleri.",
            ImageUrl = "/clinic_images/branch-08.webp",
            Status = true,
            DoctorCount = 2,
            MonthlyAppointmentCount = 420,
            BedCount = 120,
            Rating = 4.8m,
            OccupancyRate = 72,
            ThemeColor = "#2563EB"
        },
        new()
        {
            BranchId = "65A000000000000000000002",
            BranchName = "Doccure Kadıköy Tıp Merkezi",
            BranchCode = "DOC-IST-KADIKOY",
            Description = "Caferağa Mahallesi, Kadıköy / İstanbul. Çocuk sağlığı, dermatoloji ve göz hastalıkları poliklinikleri.",
            ImageUrl = "/clinic_images/branch-07.webp",
            Status = true,
            DoctorCount = 2,
            MonthlyAppointmentCount = 310,
            BedCount = 45,
            Rating = 4.7m,
            OccupancyRate = 64,
            ThemeColor = "#0D9488"
        },
        new()
        {
            BranchId = "65A000000000000000000003",
            BranchName = "Doccure Gebze Hastanesi",
            BranchCode = "DOC-KOCAELI-GEBZE",
            Description = "Osman Yılmaz Mahallesi, Gebze / Kocaeli. Ortopedi, nöroloji ve dahiliye poliklinikleri.",
            ImageUrl = "/clinic_images/branch-06.webp",
            Status = true,
            DoctorCount = 2,
            MonthlyAppointmentCount = 285,
            BedCount = 80,
            Rating = 4.6m,
            OccupancyRate = 58,
            ThemeColor = "#7C3AED"
        },
        new()
        {
            BranchId = "65A000000000000000000004",
            BranchName = "Doccure İzmit Sağlık Merkezi",
            BranchCode = "DOC-KOCAELI-IZMIT",
            Description = "Ömerağa Mahallesi, İzmit / Kocaeli. Dermatoloji, göz hastalıkları ve aile hekimliği poliklinikleri.",
            ImageUrl = "/clinic_images/branch-09.jpg",
            Status = true,
            DoctorCount = 2,
            MonthlyAppointmentCount = 260,
            BedCount = 35,
            Rating = 4.7m,
            OccupancyRate = 61,
            ThemeColor = "#D97706"
        },
        new()
        {
            BranchId = "65A000000000000000000005",
            BranchName = "Doccure Çankaya Hastanesi",
            BranchCode = "DOC-ANK-CANKAYA",
            Description = "Kızılırmak Mahallesi, Çankaya / Ankara. Kadın hastalıkları, ortopedi ve kardiyoloji poliklinikleri.",
            ImageUrl = "/clinic_images/branch-04.webp",
            Status = true,
            DoctorCount = 2,
            MonthlyAppointmentCount = 350,
            BedCount = 100,
            Rating = 4.9m,
            OccupancyRate = 69,
            ThemeColor = "#DB2777"
        },
        new()
        {
            BranchId = "65A000000000000000000006",
            BranchName = "Doccure Bakırköy Cerrahi Merkezi",
            BranchCode = "DOC-IST-BAKIRKOY",
            Description = "Ataköy 7-8-9-10. Kısım, Bakırköy / İstanbul. Genel cerrahi, gastroenteroloji ve fizik tedavi birimleri.",
            ImageUrl = "/clinic_images/branch-02.webp",
            Status = true, DoctorCount = 1, MonthlyAppointmentCount = 290, BedCount = 60,
            Rating = 4.7m, OccupancyRate = 63, ThemeColor = "#0F766E"
        },
        new()
        {
            BranchId = "65A000000000000000000007",
            BranchName = "Doccure Ataşehir Yaşam Merkezi",
            BranchCode = "DOC-IST-ATASEHIR",
            Description = "Küçükbakkalköy Mahallesi, Ataşehir / İstanbul. Üroloji, dahiliye ve check-up hizmetleri.",
            ImageUrl = "/clinic_images/branch-01.webp",
            Status = true, DoctorCount = 1, MonthlyAppointmentCount = 315, BedCount = 50,
            Rating = 4.8m, OccupancyRate = 67, ThemeColor = "#2563EB"
        },
        new()
        {
            BranchId = "65A000000000000000000008",
            BranchName = "Doccure Üsküdar Hastanesi",
            BranchCode = "DOC-IST-USKUDAR",
            Description = "Mimar Sinan Mahallesi, Üsküdar / İstanbul. İç hastalıkları, endokrinoloji ve beslenme danışmanlığı.",
            ImageUrl = "/clinic_images/branch-10.jpg",
            Status = true, DoctorCount = 1, MonthlyAppointmentCount = 275, BedCount = 70,
            Rating = 4.6m, OccupancyRate = 59, ThemeColor = "#7C3AED"
        },
        new()
        {
            BranchId = "65A000000000000000000009",
            BranchName = "Doccure Darıca Tıp Merkezi",
            BranchCode = "DOC-KOCAELI-DARICA",
            Description = "Bayramoğlu Mahallesi, Darıca / Kocaeli. Ortopedi, fizik tedavi ve rehabilitasyon poliklinikleri.",
            ImageUrl = "/clinic_images/branch-05.webp",
            Status = true, DoctorCount = 1, MonthlyAppointmentCount = 245, BedCount = 30,
            Rating = 4.6m, OccupancyRate = 56, ThemeColor = "#D97706"
        },
        new()
        {
            BranchId = "65A000000000000000000010",
            BranchName = "Doccure Başiskele Sağlık Merkezi",
            BranchCode = "DOC-KOCAELI-BASISKELE",
            Description = "Barbaros Mahallesi, Başiskele / Kocaeli. Nöroloji, fizik tedavi ve genel sağlık hizmetleri.",
            ImageUrl = "/clinic_images/branch-03.webp",
            Status = true, DoctorCount = 1, MonthlyAppointmentCount = 230, BedCount = 28,
            Rating = 4.7m, OccupancyRate = 54, ThemeColor = "#DB2777"
        }
    ];

    public static async Task SeedBranchDataAsync(
        this IServiceProvider services,
        IConfiguration configuration)
    {
        if (!configuration.GetValue<bool>("DemoData:SeedEnabled"))
        {
            return;
        }

        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        var settings = provider.GetRequiredService<IDatabaseSettings>();
        var mongoClient = provider.GetRequiredService<IMongoClient>();
        var logger = provider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("BranchDataSeeder");

        var database = mongoClient.GetDatabase(settings.DatabaseName);
        var collection = database.GetCollection<Branch>(settings.BranchCollectionName);

        var branchCodes = DemoBranches.Select(x => x.BranchCode).ToArray();
        var existingCodes = await collection
            .Find(Builders<Branch>.Filter.In(x => x.BranchCode, branchCodes))
            .Project(x => x.BranchCode)
            .ToListAsync();

        var existingCodeSet = existingCodes.ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Refresh the local image URL on existing branch records without changing their IDs or other data.
        foreach (var branch in DemoBranches)
        {
            await collection.UpdateOneAsync(
                x => x.BranchCode == branch.BranchCode,
                Builders<Branch>.Update.Set(x => x.ImageUrl, branch.ImageUrl));
        }

        var missingBranches = DemoBranches
            .Where(x => !existingCodeSet.Contains(x.BranchCode))
            .ToArray();

        if (missingBranches.Length > 0)
        {
            await collection.InsertManyAsync(missingBranches);
            logger.LogInformation(
                "Inserted {Count} clinic branches into MongoDB database {DatabaseName}.",
                missingBranches.Length,
                settings.DatabaseName);
        }
        else
        {
            logger.LogInformation("All configured clinic branches already exist.");
        }

        // Always invalidate cache so a clean reset or a repeated seed is immediately visible.
        var cache = provider.GetRequiredService<IDoccureCache>();
        await cache.RemoveAsync(AllBranchesCacheKey);
    }
}
