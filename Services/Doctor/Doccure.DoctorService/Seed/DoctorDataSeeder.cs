using Doccure.Caching;
using Doccure.DoctorService.Dtos.BranchDtos;
using Doccure.DoctorService.Entities;
using Doccure.DoctorService.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using System.Net.Http.Json;

namespace Doccure.DoctorService.Seed;

public static class DoctorDataSeeder
{
    private const string AllDoctorsCacheKey = "doctors:all:v3";
    private const string BranchSeederClientName = "BranchDataSeeder";

    private sealed record DemoDoctor(
        string Id,
        string Name,
        string Surname,
        string BranchName,
        string Email,
        string Phone,
        string ImageUrl,
        string About,
        int ExperienceYear,
        decimal PricePerHour,
        string Specialization,
        string ClinicName,
        string Address,
        string City);

    private static readonly DemoDoctor[] DemoDoctors =
    [
        new("65B000000000000000000001", "Ayşe", "Demir", "Doccure Şişli Hastanesi", "ayse.demir@demo.doccure.local", "+90 532 100 00 01", DoctorImage("woman1.jpg"), "Kardiyoloji alanında koruyucu sağlık, hipertansiyon ve kalp ritim bozuklukları üzerine çalışan uzmanlık alanında hasta değerlendirmesi ve takip hizmeti sunar.", 15, 1800m, "Kardiyoloji", "Doccure Şişli Hastanesi", "Halaskargazi Mahallesi, Şişli", "İstanbul"),
        new("65B000000000000000000002", "Burak", "Şahin", "Doccure Şişli Hastanesi", "burak.sahin@demo.doccure.local", "+90 532 100 00 02", DoctorImage("man1.jpg"), "Kulak burun boğaz hastalıkları ve baş-boyun cerrahisi alanlarında hizmet veren uzmanlık alanında hasta değerlendirmesi ve takip hizmeti sunar.", 12, 1650m, "Kulak Burun Boğaz", "Doccure Şişli Hastanesi", "Halaskargazi Mahallesi, Şişli", "İstanbul"),
        new("65B000000000000000000003", "Elif", "Kaya", "Doccure Kadıköy Tıp Merkezi", "elif.kaya@demo.doccure.local", "+90 532 100 00 03", DoctorImage("woman2.jpg"), "Çocuk sağlığı ve hastalıkları alanında çocuk gelişimi ve rutin takip süreçlerine odaklanan uzmanlık alanında hasta değerlendirmesi ve takip hizmeti sunar.", 11, 1500m, "Çocuk Sağlığı ve Hastalıkları", "Doccure Kadıköy Tıp Merkezi", "Caferağa Mahallesi, Kadıköy", "İstanbul"),
        new("65B000000000000000000004", "Mert", "Özcan", "Doccure Kadıköy Tıp Merkezi", "mert.ozcan@demo.doccure.local", "+90 532 100 00 04", DoctorImage("man2.jpg"), "Dermatoloji alanında akne, egzama ve genel cilt sağlığı konularında çalışan uzmanlık alanında hasta değerlendirmesi ve takip hizmeti sunar.", 9, 1700m, "Dermatoloji", "Doccure Kadıköy Tıp Merkezi", "Caferağa Mahallesi, Kadıköy", "İstanbul"),
        new("65B000000000000000000005", "Mehmet", "Yılmaz", "Doccure Gebze Hastanesi", "mehmet.yilmaz@demo.doccure.local", "+90 532 100 00 05", DoctorImage("man3.jpg"), "Nöroloji alanında baş ağrısı, migren ve sinir sistemi hastalıkları üzerine çalışan uzmanlık alanında hasta değerlendirmesi ve takip hizmeti sunar.", 13, 1600m, "Nöroloji", "Doccure Gebze Hastanesi", "Osman Yılmaz Mahallesi, Gebze", "Kocaeli"),
        new("65B000000000000000000006", "Can", "Arslan", "Doccure Gebze Hastanesi", "can.arslan@demo.doccure.local", "+90 532 100 00 06", DoctorImage("man4.jpg"), "Ortopedi ve travmatoloji alanında kas-iskelet sistemi ve spor yaralanmaları üzerine çalışan uzmanlık alanında hasta değerlendirmesi ve takip hizmeti sunar.", 16, 2000m, "Ortopedi ve Travmatoloji", "Doccure Gebze Hastanesi", "Osman Yılmaz Mahallesi, Gebze", "Kocaeli"),
        new("65B000000000000000000007", "Zeynep", "Çelik", "Doccure İzmit Sağlık Merkezi", "zeynep.celik@demo.doccure.local", "+90 532 100 00 07", DoctorImage("woman3.jpg"), "Dermatoloji alanında medikal cilt bakımı ve dermatolojik hastalıklar üzerine çalışan uzmanlık alanında hasta değerlendirmesi ve takip hizmeti sunar.", 9, 1550m, "Dermatoloji", "Doccure İzmit Sağlık Merkezi", "Ömerağa Mahallesi, İzmit", "Kocaeli"),
        new("65B000000000000000000008", "Derya", "Koç", "Doccure İzmit Sağlık Merkezi", "derya.koc@demo.doccure.local", "+90 532 100 00 08", DoctorImage("woman4.jpg"), "Göz hastalıkları alanında genel göz muayenesi ve görme sağlığı üzerine çalışan uzmanlık alanında hasta değerlendirmesi ve takip hizmeti sunar.", 14, 1550m, "Göz Hastalıkları", "Doccure İzmit Sağlık Merkezi", "Ömerağa Mahallesi, İzmit", "Kocaeli"),
        new("65B000000000000000000009", "Selin", "Aydın", "Doccure Çankaya Hastanesi", "selin.aydin@demo.doccure.local", "+90 532 100 00 09", DoctorImage("woman5.jpg"), "Kadın hastalıkları ve doğum alanında rutin takip ve kadın sağlığı hizmetleri sunan uzmanlık alanında hasta değerlendirmesi ve takip hizmeti sunar.", 10, 1750m, "Kadın Hastalıkları ve Doğum", "Doccure Çankaya Hastanesi", "Kızılırmak Mahallesi, Çankaya", "Ankara"),
        new("65B000000000000000000010", "Emre", "Kurt", "Doccure Çankaya Hastanesi", "emre.kurt@demo.doccure.local", "+90 532 100 00 10", DoctorImage("man5.jpg"), "Kardiyoloji alanında kalp-damar sağlığı ve risk değerlendirmesi üzerine çalışan uzmanlık alanında hasta değerlendirmesi ve takip hizmeti sunar.", 17, 1900m, "Kardiyoloji", "Doccure Çankaya Hastanesi", "Kızılırmak Mahallesi, Çankaya", "Ankara"),
        new("65B000000000000000000011", "Ebru", "Şen", "Doccure Bakırköy Cerrahi Merkezi", "ebru.sen@demo.doccure.local", "+90 555 010 30 11", DoctorImage("generated-female-01.jpg"), "Aile hekimliği ve koruyucu sağlık hizmetlerinde erişkin izlemi, kronik hastalık takibi ve rutin kontroller üzerine çalışır.", 14, 1650m, "Aile Hekimliği", "Doccure Bakırköy Cerrahi Merkezi", "Ataköy, Bakırköy", "İstanbul"),
        new("65B000000000000000000012", "Oğuz", "Yalçın", "Doccure Ataşehir Yaşam Merkezi", "oguz.yalcin@demo.doccure.local", "+90 555 010 30 12", DoctorImage("generated-male-01.jpg"), "Üroloji alanında böbrek ve idrar yolları sağlığı, erkek sağlığı ve düzenli takip süreçleriyle ilgilenir.", 12, 1850m, "Üroloji", "Doccure Ataşehir Yaşam Merkezi", "Küçükbakkalköy, Ataşehir", "İstanbul"),
        new("65B000000000000000000013", "Büşra", "Gündüz", "Doccure Üsküdar Hastanesi", "busra.gunduz@demo.doccure.local", "+90 555 010 30 13", DoctorImage("generated-female-02.jpg"), "İç hastalıkları ve endokrinoloji alanında metabolik sağlık, tiroit hastalıkları ve erişkin takipleri yürütür.", 10, 1750m, "İç Hastalıkları", "Doccure Üsküdar Hastanesi", "Mimar Sinan, Üsküdar", "İstanbul"),
        new("65B000000000000000000014", "Kaan", "Yüce", "Doccure Darıca Tıp Merkezi", "kaan.yuce@demo.doccure.local", "+90 555 010 30 14", DoctorImage("generated-male-02.jpg"), "Ortopedi ve travmatoloji alanında eklem sağlığı, spor yaralanmaları ve ameliyat sonrası rehabilitasyon süreçlerine odaklanır.", 15, 1950m, "Ortopedi ve Travmatoloji", "Doccure Darıca Tıp Merkezi", "Bayramoğlu, Darıca", "Kocaeli"),
        new("65B000000000000000000015", "Melis", "Akın", "Doccure Başiskele Sağlık Merkezi", "melis.akin@demo.doccure.local", "+90 555 010 30 15", DoctorImage("generated-female-03.jpg"), "Nöroloji alanında baş ağrısı, uyku düzeni, baş dönmesi ve nörolojik takip değerlendirmeleri yapar.", 11, 1700m, "Nöroloji", "Doccure Başiskele Sağlık Merkezi", "Barbaros, Başiskele", "Kocaeli")
    ];

    public static async Task SeedDoctorDataAsync(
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
        var httpClientFactory = provider.GetRequiredService<IHttpClientFactory>();
        var logger = provider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("DoctorDataSeeder");

        var branchClient = httpClientFactory.CreateClient(BranchSeederClientName);
        var branches = await branchClient.GetFromJsonAsync<List<BranchDto>>("api/branches");
        if (branches is null || branches.Count == 0)
        {
            throw new InvalidOperationException(
                "Doctor demo data requires seeded branches. The Branch service returned no branches.");
        }

        var branchesByName = branches
            .Where(x => !string.IsNullOrWhiteSpace(x.BranchName))
            .GroupBy(x => x.BranchName, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First().BranchId, StringComparer.OrdinalIgnoreCase);

        var database = mongoClient.GetDatabase(settings.DatabaseName);
        var collection = database.GetCollection<Doctor>(settings.DoctorCollectionName);

        var emails = DemoDoctors.Select(x => x.Email).ToArray();
        var existingDoctors = await collection
            .Find(Builders<Doctor>.Filter.In(x => x.Email, emails))
            .ToListAsync();
        var existingByEmail = existingDoctors.ToDictionary(x => x.Email, StringComparer.OrdinalIgnoreCase);

        var missingDoctors = new List<Doctor>();
        var refreshedImages = 0;
        foreach (var demo in DemoDoctors)
        {
            if (existingByEmail.TryGetValue(demo.Email, out var existingDoctor))
            {
                if (!string.Equals(existingDoctor.ImageUrl, demo.ImageUrl, StringComparison.Ordinal))
                {
                    await collection.UpdateOneAsync(
                        Builders<Doctor>.Filter.Eq(x => x.Email, demo.Email),
                        Builders<Doctor>.Update.Set(x => x.ImageUrl, demo.ImageUrl));
                    refreshedImages++;
                }

                continue;
            }

            if (!branchesByName.TryGetValue(demo.BranchName, out var branchId) ||
                string.IsNullOrWhiteSpace(branchId))
            {
                throw new InvalidOperationException(
                    $"Doctor demo data could not find branch '{demo.BranchName}'. Seed Branch service first.");
            }

            missingDoctors.Add(CreateDoctor(demo, branchId));
        }

        if (missingDoctors.Count > 0)
        {
            await collection.InsertManyAsync(missingDoctors);

            logger.LogInformation(
                "Inserted {Count} demo doctors into MongoDB database {DatabaseName}.",
                missingDoctors.Count,
                settings.DatabaseName);
        }
        else
        {
            logger.LogInformation("All configured demo doctors already exist.");
        }

        if (refreshedImages > 0)
        {
            logger.LogInformation("Refreshed {Count} existing doctor portrait paths.", refreshedImages);
        }

        // Always invalidate the current list cache, including when all seed records already exist.
        var cache = provider.GetRequiredService<IDoccureCache>();
        await cache.RemoveAsync(AllDoctorsCacheKey);
    }

    private static Doctor CreateDoctor(DemoDoctor demo, string branchId) => new()
    {
        Id = demo.Id,
        Name = demo.Name,
        Surname = demo.Surname,
        BranchId = branchId,
        Email = demo.Email,
        Phone = demo.Phone,
        ImageUrl = demo.ImageUrl,
        About = demo.About,
        ExperienceYear = demo.ExperienceYear,
        PricePerHour = demo.PricePerHour,
        Status = true,
        Educations =
        [
            new Education
            {
                SchoolName = "İstanbul Üniversitesi Tıp Fakültesi",
                Degree = "Tıp Doktoru",
                Year = "2010"
            },
            new Education
            {
                SchoolName = "Marmara Üniversitesi",
                Degree = "Uzmanlık Eğitimi",
                Year = "2015"
            }
        ],
        Experiences =
        [
            new Experience
            {
                ClinicName = demo.ClinicName,
                YearRange = $"{DateTime.UtcNow.Year - demo.ExperienceYear} - Devam ediyor"
            }
        ],
        Awards =
        [
            new Award
            {
                Title = "Hasta Deneyimi ve İletişim Başarı Ödülü",
                Year = "2023",
                Description = "Kurum içi hasta deneyimi ve iletişim değerlendirmesinde verilen hizmet ödülü."
            }
        ],
        Services =
        [
            "Genel muayene",
            "Uzman hekim değerlendirmesi",
            "Kontrol muayenesi"
        ],
        Specializations = [demo.Specialization],
        Locations =
        [
            new Location
            {
                ClinicName = demo.ClinicName,
                Address = demo.Address,
                City = demo.City,
                Price = demo.PricePerHour,
                Description = "Hafta içi randevulu hasta kabulü; kontrol ve değerlendirme hizmetleri.",
                BusinessHours = "Hafta içi 09:00 - 17:00"
            }
        ]
    };

    private static string DoctorImage(string fileName) => $"/doctor_images/{fileName}";
}
