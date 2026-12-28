using System.Net;
using System.Net.Http.Json;
using Doccure.WebUI.Dtos.PrescriptionDtos;
using Doccure.WebUI.Infrastructure.Http;

namespace Doccure.WebUI.Services.PrescriptionServices;

public sealed class PrescriptionService(HttpClient httpClient) : IPrescriptionService
{
    public async Task<ResultPrescriptionDto?> GetByAppointmentIdAsync(
        int appointmentId,
        CancellationToken cancellationToken = default)
    {
        if (appointmentId <= 0)
            throw new ArgumentOutOfRangeException(nameof(appointmentId));

        using var response = await httpClient.GetAsync(
            $"api/prescriptions/ByAppointmentId/{appointmentId}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await response.EnsureGatewaySuccessAsync(cancellationToken);
        return await response.Content.ReadFromJsonAsync<ResultPrescriptionDto>(
            cancellationToken: cancellationToken);
    }


    public async Task<List<ResultPrescriptionDto>> GetMineAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync("api/prescriptions/mine", cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<ResultPrescriptionDto>>(
            cancellationToken: cancellationToken) ?? [];
    }

    public async Task<List<ResultPrescriptionDto>> GetByPatientIdAsync(
        string patientId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(patientId);

        var escapedId = Uri.EscapeDataString(patientId);
        using var response = await httpClient.GetAsync(
            $"api/prescriptions/ByPatientId/{escapedId}", cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);

        return await response.Content.ReadFromJsonAsync<List<ResultPrescriptionDto>>(
            cancellationToken: cancellationToken) ?? [];
    }

    public async Task CreateAsync(
        CreatePrescriptionDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        using var response = await httpClient.PostAsJsonAsync(
            "api/prescriptions", request, cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
    }
}
