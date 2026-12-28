using System.Net;
using System.Net.Http.Headers;
using Doccure.Appointment.Application.Abstractions.Doctors;

namespace Doccure.Appointment.Infrastructure.Services;

public sealed class AppointmentDoctorDirectory(HttpClient httpClient): IAppointmentDoctorDirectory
{
    public async Task<DoctorAppointmentDetails?> GetDoctorAppointmentDetailsAsync(string doctorId,CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync($"api/doctors/{Uri.EscapeDataString(doctorId)}/branch", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DoctorAppointmentDetails>(cancellationToken: cancellationToken);
    }

    public async Task<AppointmentDoctorMembership?> GetCurrentDoctorMembershipAsync(string accessToken,CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "api/doctors/me/signalr-membership");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AppointmentDoctorMembership>(cancellationToken: cancellationToken);
    }
}
