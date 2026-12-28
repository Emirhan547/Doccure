using Doccure.WebUI.Dtos.PatientServices;
using System.Net;
using Doccure.WebUI.Infrastructure.Http;
using System.Net.Http.Json;

namespace Doccure.WebUI.Services.PatientServices;

public sealed class PatientService(HttpClient httpClient) : IPatientService
{
    public async Task<List<ResultPatientDto>> GetAllPatientsAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync("api/patients", cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<ResultPatientDto>>(cancellationToken: cancellationToken) ?? [];
    }


    public async Task<List<DoctorPatientDto>> GetMyPatientsAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync("api/patients/mine", cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<DoctorPatientDto>>(
            cancellationToken: cancellationToken) ?? [];
    }

    public async Task EnsureMyProfileAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsync(
            "api/patients/me/profile",
            content: null,
            cancellationToken: cancellationToken);

        await response.EnsureGatewaySuccessAsync(cancellationToken);
    }

    public async Task<int> GetMyMarketPatientIdAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync("api/patients/me/market-id", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            // Older/demo Identity users may not yet have a PatientService row.
            // Provision it once, then repeat the read.
            await EnsureMyProfileAsync(cancellationToken);

            using var retryResponse = await httpClient.GetAsync(
                "api/patients/me/market-id",
                cancellationToken);
            await retryResponse.EnsureGatewaySuccessAsync(cancellationToken);

            var retryValue = await retryResponse.Content.ReadFromJsonAsync<MarketPatientIdDto>(
                cancellationToken: cancellationToken);
            return retryValue?.PatientId > 0
                ? retryValue.PatientId
                : throw new InvalidDataException("PatientService geçerli bir PatientId döndürmedi.");
        }

        await response.EnsureGatewaySuccessAsync(cancellationToken);
        var value = await response.Content.ReadFromJsonAsync<MarketPatientIdDto>(cancellationToken: cancellationToken);
        return value?.PatientId > 0
            ? value.PatientId
            : throw new InvalidDataException("PatientService geçerli bir PatientId döndürmedi.");
    }
}
