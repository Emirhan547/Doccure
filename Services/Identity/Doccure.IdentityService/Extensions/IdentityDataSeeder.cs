using Doccure.IdentityService.Entities;
using Microsoft.AspNetCore.Identity;

namespace Doccure.IdentityService.Extensions;

public static class IdentityDataSeeder
{
    private static readonly string[] DefaultRoles =
    [
        "Admin",
        "Doctor",
        "Patient"
    ];

    private sealed record DemoAccount(
        string Id,
        string Name,
        string Surname,
        string Email,
        string PhoneNumber,
        string City,
        string Address,
        DateTime BirthDate,
        string Gender,
        string BloodGroup,
        string ImageUrl,
        string Role);

    // The IDs are deterministic so the SQL demo dataset can safely link appointments,
    // patient profiles, reviews and orders to the same fictional people on every run.
    private static readonly DemoAccount[] DemoDoctors =
    [
        Doctor("d2000000-0000-4000-8000-000000000001", "Ayşe", "Demir", "ayse.demir@demo.doccure.local", "+90 555 010 20 01", "İstanbul", "Halaskargazi Mah. Şişli / İstanbul", new DateTime(1981, 4, 12), "Kadın", "A Rh+", "doctor-01.jpg"),
        Doctor("d2000000-0000-4000-8000-000000000002", "Burak", "Şahin", "burak.sahin@demo.doccure.local", "+90 555 010 20 02", "İstanbul", "Halaskargazi Mah. Şişli / İstanbul", new DateTime(1984, 8, 23), "Erkek", "0 Rh+", "doctor-02.jpg"),
        Doctor("d2000000-0000-4000-8000-000000000003", "Elif", "Kaya", "elif.kaya@demo.doccure.local", "+90 555 010 20 03", "İstanbul", "Caferağa Mah. Kadıköy / İstanbul", new DateTime(1985, 2, 7), "Kadın", "A Rh-", "doctor-03.jpg"),
        Doctor("d2000000-0000-4000-8000-000000000004", "Mert", "Özcan", "mert.ozcan@demo.doccure.local", "+90 532 100 00 04", "İstanbul", "Caferağa Mah. Kadıköy / İstanbul", new DateTime(1987, 6, 15), "Erkek", "B Rh+", "doctor-04.jpg"),
        Doctor("d2000000-0000-4000-8000-000000000005", "Mehmet", "Yılmaz", "mehmet.yilmaz@demo.doccure.local", "+90 555 010 20 05", "Kocaeli", "Osman Yılmaz Mah. Gebze / Kocaeli", new DateTime(1980, 11, 3), "Erkek", "0 Rh-", "doctor-05.jpg"),
        Doctor("d2000000-0000-4000-8000-000000000006", "Can", "Arslan", "can.arslan@demo.doccure.local", "+90 555 010 20 06", "Kocaeli", "Osman Yılmaz Mah. Gebze / Kocaeli", new DateTime(1979, 9, 18), "Erkek", "AB Rh+", "doctor-06.jpg"),
        Doctor("d2000000-0000-4000-8000-000000000007", "Zeynep", "Çelik", "zeynep.celik@demo.doccure.local", "+90 555 010 20 07", "Kocaeli", "Ömerağa Mah. İzmit / Kocaeli", new DateTime(1986, 1, 29), "Kadın", "A Rh+", "doctor-07.jpg"),
        Doctor("d2000000-0000-4000-8000-000000000008", "Derya", "Koç", "derya.koc@demo.doccure.local", "+90 555 010 20 08", "Kocaeli", "Ömerağa Mah. İzmit / Kocaeli", new DateTime(1982, 7, 9), "Kadın", "B Rh-", "doctor-08.jpg"),
        Doctor("d2000000-0000-4000-8000-000000000009", "Selin", "Aydın", "selin.aydin@demo.doccure.local", "+90 555 010 20 09", "Ankara", "Kızılırmak Mah. Çankaya / Ankara", new DateTime(1985, 5, 21), "Kadın", "0 Rh+", "doctor-09.jpg"),
        Doctor("d2000000-0000-4000-8000-000000000010", "Emre", "Kurt", "emre.kurt@demo.doccure.local", "+90 555 010 20 10", "Ankara", "Kızılırmak Mah. Çankaya / Ankara", new DateTime(1978, 12, 2), "Erkek", "A Rh+", "doctor-10.jpg"),
        Doctor("d2000000-0000-4000-8000-000000000011", "Ebru", "Şen", "ebru.sen@demo.doccure.local", "+90 555 010 30 11", "İstanbul", "Ataköy, Bakırköy / İstanbul", new DateTime(1982, 2, 16), "Kadın", "A Rh+", "doctor-11.jpg"),
        Doctor("d2000000-0000-4000-8000-000000000012", "Oğuz", "Yalçın", "oguz.yalcin@demo.doccure.local", "+90 555 010 30 12", "İstanbul", "Küçükbakkalköy, Ataşehir / İstanbul", new DateTime(1984, 9, 6), "Erkek", "0 Rh+", "doctor-12.jpg"),
        Doctor("d2000000-0000-4000-8000-000000000013", "Büşra", "Gündüz", "busra.gunduz@demo.doccure.local", "+90 555 010 30 13", "İstanbul", "Mimar Sinan, Üsküdar / İstanbul", new DateTime(1988, 3, 27), "Kadın", "B Rh+", "doctor-03.jpg"),
        Doctor("d2000000-0000-4000-8000-000000000014", "Kaan", "Yüce", "kaan.yuce@demo.doccure.local", "+90 555 010 30 14", "Kocaeli", "Bayramoğlu, Darıca / Kocaeli", new DateTime(1980, 10, 8), "Erkek", "AB Rh+", "doctor-06.jpg"),
        Doctor("d2000000-0000-4000-8000-000000000015", "Melis", "Akın", "melis.akin@demo.doccure.local", "+90 555 010 30 15", "Kocaeli", "Barbaros, Başiskele / Kocaeli", new DateTime(1987, 7, 19), "Kadın", "0 Rh-", "doctor-08.jpg")
    ];

    private static readonly DemoAccount[] DemoPatients =
    [
        Patient("a1000000-0000-4000-8000-000000000001", "Elif", "Karaca", "elif.karaca@demo.doccure.local", "+90 555 020 30 01", "İstanbul", "Kozyatağı Mah. Kadıköy / İstanbul", new DateTime(1993, 3, 14), "Kadın", "A Rh+", "patient1.jpg"),
        Patient("a1000000-0000-4000-8000-000000000002", "Burak", "Aydın", "burak.aydin@demo.doccure.local", "+90 555 020 30 02", "İstanbul", "Yenibosna Mah. Bahçelievler / İstanbul", new DateTime(1988, 7, 8), "Erkek", "0 Rh+", "patient2.jpg"),
        Patient("a1000000-0000-4000-8000-000000000003", "Zeynep", "Yıldız", "zeynep.yildiz@demo.doccure.local", "+90 555 020 30 03", "Kocaeli", "Yahya Kaptan Mah. İzmit / Kocaeli", new DateTime(1997, 1, 26), "Kadın", "B Rh+", "patient3.jpg"),
        Patient("a1000000-0000-4000-8000-000000000004", "Cemre", "Aksoy", "cemre.aksoy@demo.doccure.local", "+90 555 020 30 04", "İstanbul", "Bostancı Mah. Kadıköy / İstanbul", new DateTime(1991, 10, 2), "Kadın", "AB Rh+", "patient4.jpg"),
        Patient("a1000000-0000-4000-8000-000000000005", "Deniz", "Arslan", "deniz.arslan@demo.doccure.local", "+90 555 020 30 05", "Kocaeli", "Gebze Center çevresi, Gebze / Kocaeli", new DateTime(1985, 4, 19), "Erkek", "A Rh-", "patient5.jpg"),
        Patient("a1000000-0000-4000-8000-000000000006", "Mehmet", "Yalçın", "mehmet.yalcin@demo.doccure.local", "+90 555 020 30 06", "Kocaeli", "Köşklü Çeşme Mah. Gebze / Kocaeli", new DateTime(1974, 12, 11), "Erkek", "0 Rh-", "patient6.jpg"),
        Patient("a1000000-0000-4000-8000-000000000007", "Selin", "Koç", "selin.koc@demo.doccure.local", "+90 555 020 30 07", "İstanbul", "Acıbadem Mah. Kadıköy / İstanbul", new DateTime(1995, 6, 30), "Kadın", "A Rh+", "patient7.jpg"),
        Patient("a1000000-0000-4000-8000-000000000008", "Ece", "Demir", "ece.demir@demo.doccure.local", "+90 555 020 30 08", "Kocaeli", "Yenikent Mah. Derince / Kocaeli", new DateTime(2000, 2, 17), "Kadın", "B Rh+", "patient8.jpg"),
        Patient("a1000000-0000-4000-8000-000000000009", "Onur", "Şahin", "onur.sahin@demo.doccure.local", "+90 555 020 30 09", "Ankara", "Bahçelievler Mah. Çankaya / Ankara", new DateTime(1982, 8, 5), "Erkek", "AB Rh-", "patient9.jpg"),
        Patient("a1000000-0000-4000-8000-000000000010", "Derya", "Kurt", "derya.kurt@demo.doccure.local", "+90 555 020 30 10", "Kocaeli", "Yenidoğan Mah. İzmit / Kocaeli", new DateTime(1990, 9, 24), "Kadın", "0 Rh+", "patient10.jpg"),
        Patient("a1000000-0000-4000-8000-000000000011", "Kerem", "Polat", "kerem.polat@demo.doccure.local", "+90 555 020 30 11", "İstanbul", "Atakent Mah. Küçükçekmece / İstanbul", new DateTime(1986, 5, 13), "Erkek", "A Rh+", "patient11.jpg"),
        Patient("a1000000-0000-4000-8000-000000000012", "Aslı", "Çetin", "asli.cetin@demo.doccure.local", "+90 555 020 30 12", "Ankara", "Aşağı Öveçler Mah. Çankaya / Ankara", new DateTime(1998, 11, 7), "Kadın", "B Rh-", "patient8.jpg"),
        Patient("a1000000-0000-4000-8000-000000000013", "Nilay", "Ergin", "nilay.ergin@demo.doccure.local", "+90 555 020 30 13", "İstanbul", "Fenerbahçe Mah. Kadıköy / İstanbul", new DateTime(1989, 3, 2), "Kadın", "0 Rh+", "patient1.jpg"),
        Patient("a1000000-0000-4000-8000-000000000014", "Oğuzhan", "Kaya", "oguzhan.kaya@demo.doccure.local", "+90 555 020 30 14", "Kocaeli", "Arapçeşme Mah. Gebze / Kocaeli", new DateTime(1979, 6, 22), "Erkek", "AB Rh+", "patient2.jpg"),
        Patient("a1000000-0000-4000-8000-000000000015", "Merve", "Güneş", "merve.gunes@demo.doccure.local", "+90 555 020 30 15", "Ankara", "Çukurambar Mah. Çankaya / Ankara", new DateTime(1994, 12, 16), "Kadın", "A Rh-", "patient3.jpg")
    ];

    public static async Task SeedIdentityRolesAsync(
        this IServiceProvider services,
        IConfiguration configuration)
    {
        if (!configuration.GetValue("Identity:SeedRoles", true))
        {
            return;
        }

        await using var scope = services.CreateAsyncScope();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("IdentityDataSeeder");

        foreach (var roleName in DefaultRoles)
        {
            if (await roleManager.RoleExistsAsync(roleName))
            {
                continue;
            }

            var result = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(x => $"{x.Code}: {x.Description}"));
                throw new InvalidOperationException($"Could not seed role '{roleName}': {errors}");
            }

            logger.LogInformation("Identity role {RoleName} created.", roleName);
        }

        await SeedConfiguredUserAsync(
            userManager,
            logger,
            configuration,
            sectionName: "BootstrapAdmin",
            roleName: "Admin",
            defaultName: "Doccure",
            defaultSurname: "Administrator",
            rejectOtherRoles: false);

        await SeedConfiguredUserAsync(
            userManager,
            logger,
            configuration,
            sectionName: "BootstrapDoctor",
            roleName: "Doctor",
            defaultName: "Mert",
            defaultSurname: "Özcan",
            rejectOtherRoles: true);

        await SeedDemoAccountsAsync(userManager, logger, configuration);
    }

    private static async Task SeedDemoAccountsAsync(
        UserManager<AppUser> userManager,
        ILogger logger,
        IConfiguration configuration)
    {
        if (!configuration.GetValue<bool>("DemoData:SeedEnabled"))
        {
            logger.LogInformation("Demo identity accounts are disabled.");
            return;
        }

        var doctorPassword = configuration["DemoData:DoctorPassword"] ?? "Doctor.Demo2026!";
        var patientPassword = configuration["DemoData:PatientPassword"] ?? "Patient.Demo2026!";

        foreach (var account in DemoDoctors)
        {
            await EnsureDemoAccountAsync(userManager, logger, account, doctorPassword);
        }

        foreach (var account in DemoPatients)
        {
            await EnsureDemoAccountAsync(userManager, logger, account, patientPassword);
        }

        logger.LogInformation(
            "Demo identity seed completed. Doctor accounts: {DoctorCount}; patient accounts: {PatientCount}.",
            DemoDoctors.Length,
            DemoPatients.Length);
    }

    private static async Task EnsureDemoAccountAsync(
        UserManager<AppUser> userManager,
        ILogger logger,
        DemoAccount account,
        string password)
    {
        var user = await userManager.FindByEmailAsync(account.Email);
        if (user is null)
        {
            var conflictingId = await userManager.FindByIdAsync(account.Id);
            if (conflictingId is not null)
            {
                throw new InvalidOperationException(
                    $"Demo account ID '{account.Id}' is already assigned to another Identity user.");
            }

            user = new AppUser
            {
                Id = account.Id,
                UserName = account.Email,
                Email = account.Email,
                EmailConfirmed = true,
                PhoneNumber = account.PhoneNumber,
                PhoneNumberConfirmed = true,
                Name = account.Name,
                Surname = account.Surname,
                City = account.City,
                Address = account.Address,
                BirthDate = account.BirthDate,
                Gender = account.Gender,
                BloodGroup = account.BloodGroup,
                ImageUrl = account.ImageUrl
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                var errors = string.Join(", ", createResult.Errors.Select(x => $"{x.Code}: {x.Description}"));
                throw new InvalidOperationException(
                    $"Could not create demo {account.Role} account '{account.Email}': {errors}");
            }

            logger.LogInformation("Demo {RoleName} account {Email} created.", account.Role, account.Email);
        }
        else
        {
            // PatientDemoDataSeeder uses deterministic AppUserIds to keep SQL demo
            // appointments, Patient profiles and Identity records aligned. Fail fast
            // instead of silently creating an orphan profile if an email was used
            // by a manually-created account with a different ID. Existing doctor
            // accounts (notably the configured Mert bootstrap account) are matched
            // by email to their MongoDB doctor document and may keep their current ID.
            if (string.Equals(account.Role, "Patient", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(user.Id, account.Id, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"Demo patient email '{account.Email}' already exists with a different Identity ID. " +
                    "The account and its password were preserved; reconcile the demo patient ID before seeding Patient profiles.");
            }

            var existingRoles = await userManager.GetRolesAsync(user);
            if (existingRoles.Any(role => !string.Equals(role, account.Role, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    $"Demo email '{account.Email}' already belongs to a user with another role. " +
                    "The existing account was not modified.");
            }

            logger.LogInformation(
                "Demo account {Email} already exists. Existing password and profile were preserved.",
                account.Email);
        }

        if (!await userManager.IsInRoleAsync(user, account.Role))
        {
            var roleResult = await userManager.AddToRoleAsync(user, account.Role);
            if (!roleResult.Succeeded)
            {
                var errors = string.Join(", ", roleResult.Errors.Select(x => x.Description));
                throw new InvalidOperationException(
                    $"Could not assign role '{account.Role}' to demo account '{account.Email}': {errors}");
            }
        }
    }

    private static async Task SeedConfiguredUserAsync(
        UserManager<AppUser> userManager,
        ILogger logger,
        IConfiguration configuration,
        string sectionName,
        string roleName,
        string defaultName,
        string defaultSurname,
        bool rejectOtherRoles)
    {
        var email = configuration[$"{sectionName}:Email"]?.Trim();
        var password = configuration[$"{sectionName}:Password"];

        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
        {
            logger.LogInformation("{SectionName} is not configured; skipping its bootstrap account.", sectionName);
            return;
        }

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                $"{sectionName}:Email and {sectionName}:Password must both be configured.");
        }

        var name = configuration[$"{sectionName}:Name"]?.Trim();
        var surname = configuration[$"{sectionName}:Surname"]?.Trim();
        var user = await userManager.FindByEmailAsync(email);
        var isNewUser = user is null;

        if (user is null)
        {
            user = new AppUser
            {
                UserName = email,
                Email = email,
                Name = string.IsNullOrWhiteSpace(name) ? defaultName : name,
                Surname = string.IsNullOrWhiteSpace(surname) ? defaultSurname : surname,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                var errors = string.Join(", ", createResult.Errors.Select(x => $"{x.Code}: {x.Description}"));
                throw new InvalidOperationException($"Could not create {roleName} bootstrap account '{email}': {errors}");
            }

            logger.LogInformation("Bootstrap {RoleName} account {Email} created.", roleName, email);
        }
        else
        {
            var existingRoles = await userManager.GetRolesAsync(user);
            if (rejectOtherRoles && existingRoles.Any(x => !string.Equals(x, roleName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    $"The account '{email}' already has a different role ({string.Join(", ", existingRoles)}). " +
                    $"A separate {roleName} account was not created or modified.");
            }

            if (!user.EmailConfirmed)
            {
                user.EmailConfirmed = true;
                var updateResult = await userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    var errors = string.Join(", ", updateResult.Errors.Select(x => x.Description));
                    throw new InvalidOperationException($"Could not confirm bootstrap account '{email}': {errors}");
                }
            }

            logger.LogInformation(
                "Bootstrap account {Email} already exists. Its existing password and profile were preserved.",
                email);
        }

        if (!await userManager.IsInRoleAsync(user, roleName))
        {
            var roleResult = await userManager.AddToRoleAsync(user, roleName);
            if (!roleResult.Succeeded)
            {
                var errors = string.Join(", ", roleResult.Errors.Select(x => x.Description));

                if (isNewUser)
                {
                    await userManager.DeleteAsync(user);
                }

                throw new InvalidOperationException(
                    $"Could not assign role '{roleName}' to bootstrap account '{email}': {errors}");
            }
        }

        logger.LogInformation("Bootstrap account {Email} has the {RoleName} role.", email, roleName);
    }

    private static DemoAccount Doctor(
        string id, string name, string surname, string email, string phone, string city,
        string address, DateTime birthDate, string gender, string bloodGroup, string imageFile) =>
        new(id, name, surname, email, phone, city, address, birthDate, gender, bloodGroup,
            DoctorImage(imageFile), "Doctor");

    private static DemoAccount Patient(
        string id, string name, string surname, string email, string phone, string city,
        string address, DateTime birthDate, string gender, string bloodGroup, string imageFile) =>
        new(id, name, surname, email, phone, city, address, birthDate, gender, bloodGroup,
            PatientImage(imageFile), "Patient");

    private static string DoctorImage(string fileName) =>
        $"/doccure-doctor-appointment-booking-bootstrap-template-admin-dashboard/assets/img/doctors/{fileName}";

    private static string PatientImage(string fileName) =>
        $"/doccure-doctor-appointment-booking-bootstrap-template-admin-dashboard/assets/img/patients/{fileName}";
}
