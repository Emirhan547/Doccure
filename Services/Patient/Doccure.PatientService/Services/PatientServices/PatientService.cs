using Doccure.PatientService.Context;
using Doccure.PatientService.Entities;
using Doccure.PatientService.Dtos.AppointmentDtos;
using Doccure.PatientService.Dtos.DoctorDtos;
using Doccure.PatientService.Dtos.IdentityDtos;
using Doccure.PatientService.Dtos.PatientDtos;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net;

namespace Doccure.PatientService.Services.PatientServices;

public class PatientService(
    PatientContext context,
    IHttpClientFactory httpClientFactory,
    IHttpContextAccessor httpContextAccessor,
    IConfiguration configuration,
    ILogger<PatientService> logger) : IPatientService
{
    public Task<bool> ExistsByAppUserIdAsync(
        string appUserId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(appUserId))
        {
            return Task.FromResult(false);
        }

        return context.Patients.AsNoTracking()
            .AnyAsync(patient => patient.AppUserId == appUserId, cancellationToken);
    }

    public async Task<int> EnsureProfileExistsAsync(
        string appUserId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(appUserId))
            throw new ArgumentException("AppUserId zorunludur.", nameof(appUserId));

        var normalizedAppUserId = appUserId.Trim();
        var existingPatientId = await context.Patients
            .AsNoTracking()
            .Where(patient => patient.AppUserId == normalizedAppUserId)
            .Select(patient => (int?)patient.Id)
            .SingleOrDefaultAsync(cancellationToken);

        if (existingPatientId.HasValue)
            return existingPatientId.Value;

        // Patient is the service-owned profile that links an Identity user to
        // patient-specific data. Optional demographic details are completed later.
        var patient = new Patient
        {
            AppUserId = normalizedAppUserId,
            TcKimlikNo = string.Empty,
            InsuranceType = "Belirtilmedi",
            CreatedDate = DateTime.UtcNow,
            Status = true
        };

        context.Patients.Add(patient);
        await context.SaveChangesAsync(cancellationToken);
        return patient.Id;
    }

    public async Task<int?> GetPatientIdByAppUserIdAsync(
        string appUserId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(appUserId))
        {
            return null;
        }

        return await context.Patients
            .AsNoTracking()
            .Where(patient => patient.AppUserId == appUserId)
            .Select(patient => (int?)patient.Id)
            .SingleOrDefaultAsync(cancellationToken);
    }


    public async Task<List<DoctorPatientDto>> GetMyPatientsAsync(
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Doctor patient lookup started.");

        var authorizationHeader = httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
        if (!AuthenticationHeaderValue.TryParse(authorizationHeader, out var authorization) ||
            !string.Equals(authorization.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(authorization.Parameter))
        {
            logger.LogWarning("Doctor patient lookup stopped: the incoming request has no Bearer access token.");
            throw new UnauthorizedAccessException("A valid doctor access token is required.");
        }

        // AppointmentService returns only appointments belonging to the authenticated doctor.
        // Patient IDs are therefore derived from a trusted, doctor-scoped query, not user input.
        var appointmentClient = httpClientFactory.CreateClient("AppointmentService");
        using var appointmentRequest = new HttpRequestMessage(HttpMethod.Get, "api/appointments/mine");
        appointmentRequest.Headers.Authorization = authorization;
        using var appointmentResponse = await appointmentClient.SendAsync(appointmentRequest, cancellationToken);

        if (!appointmentResponse.IsSuccessStatusCode)
        {
            logger.LogWarning(
                "Doctor patient lookup failed while requesting AppointmentService. StatusCode: {StatusCode}.",
                (int)appointmentResponse.StatusCode);
            throw new HttpRequestException(
                "Doctor appointments could not be loaded.",
                null,
                appointmentResponse.StatusCode);
        }

        var appointments = await appointmentResponse.Content.ReadFromJsonAsync<List<DoctorAppointmentDto>>(
            cancellationToken: cancellationToken) ?? [];

        var appointmentsByPatient = appointments
            .Where(x => !string.IsNullOrWhiteSpace(x.PatientId) &&
                !string.Equals(x.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
            .GroupBy(x => x.PatientId.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group.OrderByDescending(x => x.AppointmentDate).ToList(),
                StringComparer.OrdinalIgnoreCase);

        logger.LogInformation(
            "Doctor patient lookup: AppointmentService returned {AppointmentCount} appointments and {DistinctPatientCount} distinct non-cancelled patient references.",
            appointments.Count,
            appointmentsByPatient.Count);

        if (appointmentsByPatient.Count == 0)
        {
            logger.LogWarning(
                "Doctor patient lookup returned no patients because no appointment contained a PatientId or all appointments were cancelled.");
            return [];
        }

        // Only active PatientService profiles are included in the doctor's patient list.
        var patientIds = appointmentsByPatient.Keys.ToList();
        var profiles = await context.Patients
            .AsNoTracking()
            .Where(patient => patient.Status && patientIds.Contains(patient.AppUserId))
            .ToListAsync(cancellationToken);

        logger.LogInformation(
            "Doctor patient lookup: {ProfileCount} active PatientService profiles matched the appointment patient references.",
            profiles.Count);

        if (profiles.Count == 0)
        {
            logger.LogWarning(
                "Doctor patient lookup returned no patients: AppointmentService supplied {PatientReferenceCount} patient references but none matched an active PatientService profile.",
                patientIds.Count);
            return [];
        }

        // IdentityService's public profile endpoint correctly prevents doctors from reading
        // arbitrary patients. PatientService uses a private service key for this bounded lookup.
        var internalServiceKey = configuration["InternalService:ApiKey"];
        if (string.IsNullOrWhiteSpace(internalServiceKey))
        {
            logger.LogError("Doctor patient lookup cannot continue: InternalService:ApiKey is not configured.");
            throw new InvalidOperationException("InternalService:ApiKey is not configured for PatientService.");
        }

        var identityClient = httpClientFactory.CreateClient("IdentityService");
        using var identityRequest = new HttpRequestMessage(HttpMethod.Post, "api/users/internal/batch")
        {
            Content = JsonContent.Create(new
            {
                userIds = profiles
                    .Select(x => x.AppUserId.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList()
            })
        };
        identityRequest.Headers.Add("X-Doccure-Service-Key", internalServiceKey);
        using var identityResponse = await identityClient.SendAsync(identityRequest, cancellationToken);

        if (!identityResponse.IsSuccessStatusCode)
        {
            logger.LogWarning(
                "Doctor patient lookup failed while requesting IdentityService batch profile data. StatusCode: {StatusCode}.",
                (int)identityResponse.StatusCode);
            throw new HttpRequestException(
                "Patient profile details could not be loaded from IdentityService.",
                null,
                identityResponse.StatusCode);
        }

        var identityUsers = await identityResponse.Content.ReadFromJsonAsync<List<IdentityUserDto>>(
            cancellationToken: cancellationToken) ?? [];

        // Identity IDs are GUID strings. Compare without case sensitivity and tolerate
        // duplicate rows defensively instead of letting ToDictionary throw.
        var identityById = identityUsers
            .Where(x => !string.IsNullOrWhiteSpace(x.Id))
            .GroupBy(x => x.Id.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group.First(),
                StringComparer.OrdinalIgnoreCase);

        logger.LogInformation(
            "Doctor patient lookup: IdentityService returned {IdentityUserCount} profiles for {RequestedProfileCount} requested patient profiles.",
            identityById.Count,
            profiles.Count);

        var result = new List<DoctorPatientDto>(profiles.Count);
        var profilesWithoutIdentity = 0;

        foreach (var profile in profiles)
        {
            var profileAppUserId = profile.AppUserId.Trim();
            identityById.TryGetValue(profileAppUserId, out var identityUser);

            if (identityUser is null)
            {
                profilesWithoutIdentity++;
                logger.LogWarning(
                    "A PatientService profile has no matching IdentityService user. A limited patient row will still be returned.");
            }

            var patientAppointments = appointmentsByPatient.GetValueOrDefault(profileAppUserId) ?? [];
            var lastAppointment = patientAppointments.FirstOrDefault();
            var fullName = identityUser is null
                ? "Hasta bilgisi eksik"
                : string.Join(" ", new[] { identityUser.Name, identityUser.Surname }
                    .Where(value => !string.IsNullOrWhiteSpace(value))).Trim();

            result.Add(new DoctorPatientDto
            {
                AppUserId = profile.AppUserId,
                FullName = string.IsNullOrWhiteSpace(fullName) ? "Hasta" : fullName,
                Email = identityUser?.Email,
                PhoneNumber = identityUser?.PhoneNumber,
                Gender = identityUser?.Gender,
                BirthDate = identityUser?.BirthDate,
                BloodGroup = identityUser?.BloodGroup,
                ImageUrl = identityUser?.ImageUrl,
                City = identityUser?.City,
                Address = identityUser?.Address,
                AppointmentCount = patientAppointments.Count,
                LastAppointmentId = lastAppointment?.AppointmentId ?? 0,
                LastAppointmentDate = lastAppointment?.AppointmentDate,
                LastAppointmentStatus = lastAppointment?.Status
            });
        }

        var orderedResult = result
            .OrderBy(x => x.FullName, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        logger.LogInformation(
            "Doctor patient lookup completed. Final patient count: {PatientCount}. Profiles without IdentityService data: {MissingIdentityCount}.",
            orderedResult.Count,
            profilesWithoutIdentity);

        return orderedResult;
    }

    public async Task<List<ResultPatientDto>> GetAllPatientsAsync()
    {
        var patients = await context.Patients.AsNoTracking().ToListAsync();

        var result = new List<ResultPatientDto>();
        var identityClient = httpClientFactory.CreateClient("IdentityService");
        var appointmentClient = httpClientFactory.CreateClient("AppointmentService");
        var doctorClient = httpClientFactory.CreateClient("DoctorService");
        var authorizationHeader = httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();

        if (!string.IsNullOrWhiteSpace(authorizationHeader) &&
            AuthenticationHeaderValue.TryParse(authorizationHeader, out var authorization))
        {
            identityClient.DefaultRequestHeaders.Authorization = authorization;
            appointmentClient.DefaultRequestHeaders.Authorization = authorization;
            doctorClient.DefaultRequestHeaders.Authorization = authorization;
        }

        foreach (var patient in patients)
        {
            var identityUser = await identityClient
                .GetFromJsonAsync<IdentityUserDto>($"api/users/{patient.AppUserId}");

            var lastAppointment = await appointmentClient
                .GetFromJsonAsync<LastAppointmentDto>(
                    $"api/appointments/patient/{patient.AppUserId}/last");

            DoctorSummaryDto? doctor = null;

            if (lastAppointment != null && !string.IsNullOrEmpty(lastAppointment.DoctorId))
            {
                doctor = await doctorClient
                    .GetFromJsonAsync<DoctorSummaryDto>(
                        $"api/doctors/{lastAppointment.DoctorId}/summary");
            }

            result.Add(new ResultPatientDto
            {
                PatientId = patient.Id,
                AppUserId = patient.AppUserId,
                TcKimlikNo = patient.TcKimlikNo,
                InsuranceType = patient.InsuranceType,
                CreatedDate = patient.CreatedDate,
                Status = patient.Status,
                Name = identityUser?.Name,
                Surname = identityUser?.Surname,
                FullName = $"{identityUser?.Name} {identityUser?.Surname}",
                Email = identityUser?.Email,
                PhoneNumber = identityUser?.PhoneNumber,
                Gender = identityUser?.Gender,
                BirthDate = identityUser?.BirthDate,
                BloodGroup = identityUser?.BloodGroup,
                ImageUrl = identityUser?.ImageUrl,
                City = identityUser?.City,
                Address = identityUser?.Address,
                LastVisitDate = lastAppointment?.AppointmentDate,
                CurrentDiagnosis = lastAppointment?.Diagnosis,
                DoctorId = doctor?.DoctorId,
                DoctorName = doctor != null ? $"{doctor.Name} {doctor.Surname}" : null,
                BranchId = doctor?.BranchId,
                BranchName = doctor?.BranchName
            });
        }

        return result;
    }
}
