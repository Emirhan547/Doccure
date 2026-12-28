using Doccure.SearchService.Context;
using Doccure.SearchService.Entities;
using Doccure.SearchService.Models;
using Elastic.Clients.Elasticsearch;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Doccure.SearchService.Seed;

public static class SearchDoctorDataSeeder
{
    private const string IndexName = "doctors-v2";

    private sealed record DemoDoctor(
        string FullName,
        string Speciality,
        string BranchName,
        string City,
        double Rating,
        int ExperienceYear,
        bool IsAvailable,
        string ImageUrl);

    // These entries mirror the fifteen demo doctors created by DoctorDataSeeder.
    // They populate SearchDbContext's read model; they do not create doctors in MongoDB.
    private static readonly DemoDoctor[] DemoDoctors =
    [
        new("Ayşe Demir", "Kardiyoloji", "Doccure Şişli Hastanesi", "İstanbul", 4.8, 15, true, DoctorImage("woman1.jpg")),
        new("Burak Şahin", "Kulak Burun Boğaz", "Doccure Şişli Hastanesi", "İstanbul", 4.7, 12, true, DoctorImage("man1.jpg")),
        new("Elif Kaya", "Çocuk Sağlığı ve Hastalıkları", "Doccure Kadıköy Tıp Merkezi", "İstanbul", 4.9, 11, true, DoctorImage("woman2.jpg")),
        new("Mert Özcan", "Dermatoloji", "Doccure Kadıköy Tıp Merkezi", "İstanbul", 4.6, 9, true, DoctorImage("man2.jpg")),
        new("Mehmet Yılmaz", "Nöroloji", "Doccure Gebze Hastanesi", "Kocaeli", 4.8, 13, true, DoctorImage("man3.jpg")),
        new("Can Arslan", "Ortopedi ve Travmatoloji", "Doccure Gebze Hastanesi", "Kocaeli", 4.7, 16, true, DoctorImage("man4.jpg")),
        new("Zeynep Çelik", "Dermatoloji", "Doccure İzmit Sağlık Merkezi", "Kocaeli", 4.9, 9, true, DoctorImage("woman3.jpg")),
        new("Derya Koç", "Göz Hastalıkları", "Doccure İzmit Sağlık Merkezi", "Kocaeli", 4.7, 14, true, DoctorImage("woman4.jpg")),
        new("Selin Aydın", "Kadın Hastalıkları ve Doğum", "Doccure Çankaya Hastanesi", "Ankara", 4.8, 10, true, DoctorImage("woman5.jpg")),
        new("Emre Kurt", "Kardiyoloji", "Doccure Çankaya Hastanesi", "Ankara", 4.9, 17, true, DoctorImage("man5.jpg")),
        new("Ebru Şen", "Aile Hekimliği", "Doccure Bakırköy Cerrahi Merkezi", "İstanbul", 4.8, 14, true, DoctorImage("generated-female-01.jpg")),
        new("Oğuz Yalçın", "Üroloji", "Doccure Ataşehir Yaşam Merkezi", "İstanbul", 4.7, 12, true, DoctorImage("generated-male-01.jpg")),
        new("Büşra Gündüz", "İç Hastalıkları", "Doccure Üsküdar Hastanesi", "İstanbul", 4.9, 10, true, DoctorImage("generated-female-02.jpg")),
        new("Kaan Yüce", "Ortopedi ve Travmatoloji", "Doccure Darıca Tıp Merkezi", "Kocaeli", 4.8, 15, true, DoctorImage("generated-male-02.jpg")),
        new("Melis Akın", "Nöroloji", "Doccure Başiskele Sağlık Merkezi", "Kocaeli", 4.7, 11, true, DoctorImage("generated-female-03.jpg"))
    ];

    public static async Task SeedDoctorSearchDataAsync(
        this IServiceProvider services,
        IConfiguration configuration)
    {
        if (!configuration.GetValue<bool>("DemoData:SeedEnabled"))
        {
            return;
        }

        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        var context = provider.GetRequiredService<SearchDbContext>();
        var elasticsearch = provider.GetRequiredService<ElasticsearchClient>();
        var logger = provider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("SearchDoctorDataSeeder");

        var existingDoctors = await context.Doctors.ToListAsync();
        var existingByKey = existingDoctors.ToDictionary(
            x => BuildKey(x.FullName, x.BranchName),
            StringComparer.OrdinalIgnoreCase);

        var insertedCount = 0;
        var updatedImages = 0;

        foreach (var demoDoctor in DemoDoctors)
        {
            var key = BuildKey(demoDoctor.FullName, demoDoctor.BranchName);
            if (existingByKey.TryGetValue(key, out var existingDoctor))
            {
                if (!string.Equals(existingDoctor.ImageUrl, demoDoctor.ImageUrl, StringComparison.Ordinal))
                {
                    existingDoctor.ImageUrl = demoDoctor.ImageUrl;
                    updatedImages++;
                }

                continue;
            }

            var newDoctor = new Doctor
            {
                FullName = demoDoctor.FullName,
                Speciality = demoDoctor.Speciality,
                BranchName = demoDoctor.BranchName,
                City = demoDoctor.City,
                Rating = demoDoctor.Rating,
                ExperienceYear = demoDoctor.ExperienceYear,
                IsAvailable = demoDoctor.IsAvailable,
                ImageUrl = demoDoctor.ImageUrl
            };

            context.Doctors.Add(newDoctor);
            existingByKey.Add(key, newDoctor);
            insertedCount++;
        }

        if (insertedCount > 0 || updatedImages > 0)
        {
            await context.SaveChangesAsync();
        }

        logger.LogInformation(
            "Search doctor catalogue: inserted {InsertedCount} records and refreshed {UpdatedImageCount} portrait paths.",
            insertedCount,
            updatedImages);

        await EnsureIndexAsync(elasticsearch);
        await IndexDoctorsAsync(context, elasticsearch, logger);
    }

    private static async Task EnsureIndexAsync(ElasticsearchClient elasticsearch)
    {
        var existsResponse = await elasticsearch.Indices.ExistsAsync(IndexName);
        if (existsResponse.Exists)
        {
            return;
        }

        var createResponse = await elasticsearch.Indices.CreateAsync(
            IndexName,
            c => c.Mappings(m => m.Properties(p => p
                .IntegerNumber("doctorId")
                .Text("fullName", t => t.Fields(f => f.Keyword("keyword")))
                .Text("speciality", t => t.Fields(f => f.Keyword("keyword")))
                .Text("branchName", t => t.Fields(f => f.Keyword("keyword")))
                .Text("city", t => t.Fields(f => f.Keyword("keyword")))
                .DoubleNumber("rating")
                .IntegerNumber("experienceYear")
                .Boolean("isAvailable")
                .Keyword("imageUrl"))));

        if (!createResponse.IsValidResponse)
        {
            throw new InvalidOperationException(
                $"Elasticsearch '{IndexName}' index could not be created.");
        }
    }

    private static async Task IndexDoctorsAsync(
        SearchDbContext context,
        ElasticsearchClient elasticsearch,
        ILogger logger)
    {
        var doctors = await context.Doctors
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync();

        foreach (var doctor in doctors)
        {
            var document = new DoctorSearchDocument
            {
                DoctorId = doctor.Id,
                FullName = doctor.FullName,
                Speciality = doctor.Speciality,
                BranchName = doctor.BranchName,
                City = doctor.City,
                Rating = doctor.Rating,
                ExperienceYear = doctor.ExperienceYear,
                IsAvailable = doctor.IsAvailable,
                ImageUrl = doctor.ImageUrl
            };

            var response = await elasticsearch.IndexAsync(
                document,
                request => request
                    .Index(IndexName)
                    .Id(document.DoctorId));

            if (!response.IsValidResponse)
            {
                throw new InvalidOperationException(
                    $"Doctor search document could not be indexed. Search database doctor ID: {doctor.Id}.");
            }
        }

        logger.LogInformation(
            "Indexed {DoctorCount} doctors into Elasticsearch index {IndexName}.",
            doctors.Count,
            IndexName);
    }

    private static string BuildKey(string fullName, string branchName) =>
        $"{fullName.Trim()}|{branchName.Trim()}";

    private static string DoctorImage(string fileName) => $"/doctor_images/{fileName}";
}
