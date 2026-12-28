using Doccure.WebUI.Dtos.BranchDtos;
using Doccure.WebUI.Infrastructure.Http;
using Newtonsoft.Json;
using System.Text;

namespace Doccure.WebUI.Services.BranchServices;

public sealed class BranchService(HttpClient httpClient) : IBranchService
{
    public async Task CreateBranchAsync(CreateBranchDto createBranchDto)
    {
        ArgumentNullException.ThrowIfNull(createBranchDto);

        using var content = CreateJsonContent(createBranchDto);
        using var response = await httpClient.PostAsync("api/branches", content);
        await response.EnsureGatewaySuccessAsync();
    }

    public async Task DeleteBranchAsync(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        var encodedId = Uri.EscapeDataString(id);
        using var response = await httpClient.DeleteAsync($"api/branches?id={encodedId}");
        await response.EnsureGatewaySuccessAsync();
    }

    public async Task<List<ResultBranchDto>> GetAllBranchesAsync()
    {
        using var response = await httpClient.GetAsync("api/branches");
        await response.EnsureGatewaySuccessAsync();

        var json = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<List<ResultBranchDto>>(json) ?? [];
    }

    public async Task<GetByIdBranchDto> GetBranchByIdAsync(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        var encodedId = Uri.EscapeDataString(id);
        using var response = await httpClient.GetAsync($"api/branches/{encodedId}");
        await response.EnsureGatewaySuccessAsync();

        var json = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<GetByIdBranchDto>(json)
            ?? throw new InvalidOperationException("Branch API boş bir yanıt döndürdü.");
    }

    public async Task UpdateBranchAsync(UpdateBranchDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        using var content = CreateJsonContent(dto);
        using var response = await httpClient.PutAsync("api/branches", content);
        await response.EnsureGatewaySuccessAsync();
    }

    private static StringContent CreateJsonContent<T>(T value)
    {
        var json = JsonConvert.SerializeObject(value);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }
}
