using Doccure.WebUI.Dtos.ProductDtos;
using Doccure.WebUI.Infrastructure.Http;
using Newtonsoft.Json;
using System.Text;

namespace Doccure.WebUI.Services.ProductServices;

public sealed class ProductService(HttpClient httpClient) : IProductService
{
    public async Task<List<ResultProductDto>> GetAllProductsAsync()
    {
        using var response = await httpClient.GetAsync("api/products");
        await response.EnsureGatewaySuccessAsync();

        var json = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<List<ResultProductDto>>(json) ?? [];
    }

    public async Task<GetByIdProductDto> GetProductByIdAsync(int id)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));

        using var response = await httpClient.GetAsync($"api/products/{id}");
        await response.EnsureGatewaySuccessAsync();

        var json = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<GetByIdProductDto>(json)
            ?? throw new InvalidOperationException("Product API boş bir yanıt döndürdü.");
    }

    public async Task CreateProductAsync(CreateProductDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        using var content = CreateJsonContent(dto);
        using var response = await httpClient.PostAsync("api/products", content);
        await response.EnsureGatewaySuccessAsync();
    }

    public async Task UpdateProductAsync(UpdateProductDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        using var content = CreateJsonContent(dto);
        using var response = await httpClient.PutAsync("api/products", content);
        await response.EnsureGatewaySuccessAsync();
    }

    public async Task DeleteProductAsync(int id)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
        using var response = await httpClient.DeleteAsync($"api/products/{id}");
        await response.EnsureGatewaySuccessAsync();
    }

    private static StringContent CreateJsonContent<T>(T value)
    {
        var json = JsonConvert.SerializeObject(value);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }
}
