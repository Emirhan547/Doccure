using Doccure.Appointment.Application.Abstractions.Doctors;
using System.Net;


namespace Doccure.Appointment.Infrastructure.Services;

public sealed class AppointmentDoctorDirectory(HttpClient httpClient) : IAppointmentDoctorDirectory
{
    public async Task<string> GetBranchIdAsync(
        string doctorId,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            $"api/doctors/{Uri.EscapeDataString(doctorId)}/branch",
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new KeyNotFoundException($"Doctor '{doctorId}' was not found.");
        }

        response.EnsureSuccessStatusCode();

        var doctor = await response.Content.ReadFromJsonAsync<DoctorBranchLookupDto>(
            cancellationToken: cancellationToken);

        if (doctor is null || string.IsNullOrWhiteSpace(doctor.BranchId))
        {
            throw new InvalidOperationException(
                $"Doctor '{doctorId}' does not have a valid branch assignment.");
        }

        return doctor.BranchId;
    }
}
