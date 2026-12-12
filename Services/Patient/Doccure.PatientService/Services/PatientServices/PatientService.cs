using Doccure.PatientService.Context;
using Doccure.PatientService.Dtos.AppointmentDtos;
using Doccure.PatientService.Dtos.DoctorDtos;
using Doccure.PatientService.Dtos.IdentityDtos;
using Doccure.PatientService.Dtos.PatientDtos;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;

namespace Doccure.PatientService.Services.PatientServices;

public class PatientService(PatientContext _context, IHttpClientFactory _httpClientFactory, IHttpContextAccessor _httpContextAccessor) : IPatientService
{

    public async Task<List<ResultPatientDto>> GetAllPatientsAsync()
    {
        var patients = await _context.Patients.ToListAsync();

        var result = new List<ResultPatientDto>();
        var identityClient = _httpClientFactory.CreateClient("IdentityService");
        var appointmentClient = _httpClientFactory.CreateClient("AppointmentService");
        var doctorClient = _httpClientFactory.CreateClient("DoctorService");
        var authorizationHeader = _httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();

        if (!string.IsNullOrWhiteSpace(authorizationHeader) &&
            AuthenticationHeaderValue.TryParse(authorizationHeader, out var authorization))
        {
            identityClient.DefaultRequestHeaders.Authorization = authorization;
            appointmentClient.DefaultRequestHeaders.Authorization = authorization;
            doctorClient.DefaultRequestHeaders.Authorization = authorization;
        }

        foreach (var patient in patients)
        {
            // IDENTITY: forward the caller's JWT to the protected profile endpoint.
            var identityUser = await identityClient
                .GetFromJsonAsync<IdentityUserDto>($"api/users/{patient.AppUserId}");

            // LAST APPOINTMENT
            var lastAppointment = await appointmentClient
                .GetFromJsonAsync<LastAppointmentDto>(
                    $"api/appointments/patient/{patient.AppUserId}/last");

            DoctorSummaryDto? doctor = null;

            // DOCTOR + BRANCH
            if (lastAppointment != null &&
                !string.IsNullOrEmpty(lastAppointment.DoctorId))
            {
                doctor = await doctorClient
                    .GetFromJsonAsync<DoctorSummaryDto>(
                        $"api/doctors/{lastAppointment.DoctorId}/summary");
            }

            var dto = new ResultPatientDto
            {
                PatientId = patient.Id,
                AppUserId = patient.AppUserId,
                TcKimlikNo = patient.TcKimlikNo,
                InsuranceType = patient.InsuranceType,
                CreatedDate = patient.CreatedDate,
                Status = patient.Status,

                // IDENTITY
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

                // APPOINTMENT
                LastVisitDate = lastAppointment?.AppointmentDate,
                CurrentDiagnosis = lastAppointment?.Diagnosis,

                // DOCTOR
                DoctorId = doctor?.DoctorId,
                DoctorName = doctor != null
                    ? $"{doctor.Name} {doctor.Surname}"
                    : null,

                // BRANCH
                BranchId = doctor?.BranchId,
                BranchName = doctor?.BranchName
            };

            result.Add(dto);
        }

        return result;
    }
}
