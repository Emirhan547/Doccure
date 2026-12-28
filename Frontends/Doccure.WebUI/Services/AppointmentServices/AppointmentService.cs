using System.Net;
using System.Net.Http.Json;
using Doccure.WebUI.Dtos.AppointmentDtos;
using Doccure.WebUI.Infrastructure.Http;
using Newtonsoft.Json;

namespace Doccure.WebUI.Services.AppointmentServices;

public sealed class AppointmentService(HttpClient httpClient) : IAppointmentService
{
    public async Task<List<ResultAppointmentDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync("api/appointments", cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonConvert.DeserializeObject<List<ResultAppointmentDto>>(json) ?? [];
    }

    public async Task<List<ResultAppointmentDto>> GetMineAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync("api/appointments/mine", cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonConvert.DeserializeObject<List<ResultAppointmentDto>>(json) ?? [];
    }

    public async Task<GetAppointmentByIdDto?> GetByIdAsync(
        int appointmentId,
        CancellationToken cancellationToken = default)
    {
        if (appointmentId <= 0)
            throw new ArgumentOutOfRangeException(nameof(appointmentId));

        using var response = await httpClient.GetAsync($"api/appointments/{appointmentId}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await response.EnsureGatewaySuccessAsync(cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonConvert.DeserializeObject<GetAppointmentByIdDto>(json);
    }

    public async Task<int> CreateAsync(
        CreateAppointmentRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        using var response = await httpClient.PostAsJsonAsync(
            "api/appointments",
            request,
            cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<CreateAppointmentResponse>(
            cancellationToken: cancellationToken);

        return result?.AppointmentId > 0
            ? result.AppointmentId
            : throw new InvalidDataException("Appointment API geçerli bir AppointmentId döndürmedi.");
    }

    public async Task UpdateAsync(
        UpdateAppointmentRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        using var response = await httpClient.PutAsJsonAsync(
            "api/appointments",
            request,
            cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
    }

    public async Task CancelAsync(int appointmentId, CancellationToken cancellationToken = default)
    {
        if (appointmentId <= 0)
            throw new ArgumentOutOfRangeException(nameof(appointmentId));

        using var response = await httpClient.DeleteAsync(
            $"api/appointments/{appointmentId}",
            cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
    }
}
