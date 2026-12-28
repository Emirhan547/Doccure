using Doccure.WebUI.Dtos.PharmacyDtos;
using Doccure.WebUI.Infrastructure.Http;
using Newtonsoft.Json;
using System.Text;

namespace Doccure.WebUI.Services.MedicineServices;

public sealed class MedicineService(HttpClient httpClient) : IMedicineService
{
    public async Task<List<ResultMedicineDto>> GetAllMedicinesAsync()
    {
        using var response = await httpClient.GetAsync("api/medicines");
        await response.EnsureGatewaySuccessAsync();

        var json = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<List<ResultMedicineDto>>(json) ?? [];
    }

    public async Task<GetByIdMedicineDto> GetMedicineByIdAsync(int id)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));

        using var response = await httpClient.GetAsync($"api/medicines/{id}");
        await response.EnsureGatewaySuccessAsync();

        var json = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<GetByIdMedicineDto>(json)
            ?? throw new InvalidOperationException("Medicine API boş bir yanıt döndürdü.");
    }

    public async Task CreateMedicineAsync(CreateMedicineDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        using var content = CreateJsonContent(dto);
        using var response = await httpClient.PostAsync("api/medicines", content);
        await response.EnsureGatewaySuccessAsync();
    }

    public async Task UpdateMedicineAsync(UpdateMedicineDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        using var content = CreateJsonContent(dto);
        using var response = await httpClient.PutAsync("api/medicines", content);
        await response.EnsureGatewaySuccessAsync();
    }

    public async Task DeleteMedicineAsync(int id)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
        using var response = await httpClient.DeleteAsync($"api/medicines/{id}");
        await response.EnsureGatewaySuccessAsync();
    }

    private static StringContent CreateJsonContent<T>(T value)
    {
        var json = JsonConvert.SerializeObject(value);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }
}
