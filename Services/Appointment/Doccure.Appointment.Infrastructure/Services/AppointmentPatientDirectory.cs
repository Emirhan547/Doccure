using System.Net;
using System.Net.Http.Headers;
using Doccure.Appointment.Application.Abstractions.Patients;

namespace Doccure.Appointment.Infrastructure.Services;

public sealed class AppointmentPatientDirectory(HttpClient httpClient): IAppointmentPatientDirectory
{
    public async Task<bool> ExistsAsync(string patientAppUserId,string accessToken,CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get,$"api/patients/{Uri.EscapeDataString(patientAppUserId)}/exists");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return false;

        response.EnsureSuccessStatusCode();
        return true;
    }
}
