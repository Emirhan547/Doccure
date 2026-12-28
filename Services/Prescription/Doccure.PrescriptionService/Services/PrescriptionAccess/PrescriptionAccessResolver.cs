using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Doccure.PrescriptionService.Services.PrescriptionAccess;

public sealed class PrescriptionAccessResolver(IHttpClientFactory httpClientFactory)
    : IPrescriptionAccessResolver
{
    public async Task<PrescriptionAppointmentAccess?> GetAppointmentAsync(
        int appointmentId,
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient("AppointmentService");
        using var request = new HttpRequestMessage(
            HttpMethod.Get, $"api/appointments/{appointmentId}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await client.SendAsync(request, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        var appointment = await response.Content.ReadFromJsonAsync<AppointmentResponse>(
            cancellationToken: cancellationToken);

        return appointment is null
            ? null
            : new PrescriptionAppointmentAccess(
                appointment.AppointmentId,
                appointment.DoctorId,
                appointment.PatientId,
                appointment.Status);
    }

    public async Task<string?> GetCurrentDoctorIdAsync(
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient("DoctorService");
        using var request = new HttpRequestMessage(
            HttpMethod.Get, "api/doctors/me/signalr-membership");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await client.SendAsync(request, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        var membership = await response.Content.ReadFromJsonAsync<DoctorMembershipResponse>(
            cancellationToken: cancellationToken);

        return membership?.DoctorId;
    }

    private sealed record AppointmentResponse(
        int AppointmentId,
        string DoctorId,
        string PatientId,
        DateTime AppointmentDate,
        string Status,
        decimal Price);

    private sealed record DoctorMembershipResponse(string DoctorId, string BranchId);
}
