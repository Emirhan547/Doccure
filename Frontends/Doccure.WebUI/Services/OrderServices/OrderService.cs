using Doccure.WebUI.Dtos.OrderDtos;
using Doccure.WebUI.Infrastructure.Http;
using System.Net.Http.Json;

namespace Doccure.WebUI.Services.OrderServices;

public sealed class OrderService(HttpClient httpClient) : IOrderService
{
    public async Task<List<ResultOrderDto>> GetAllOrdersAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync("api/orders", cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<ResultOrderDto>>(cancellationToken: cancellationToken) ?? [];
    }

    public async Task<List<ResultOrderDto>> GetMyOrdersAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync("api/orders/mine", cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<ResultOrderDto>>(cancellationToken: cancellationToken) ?? [];
    }

    public async Task<GetByIdOrderDto> GetByIdOrderAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync($"api/orders/{id}", cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
        return await response.Content.ReadFromJsonAsync<GetByIdOrderDto>(cancellationToken: cancellationToken)
            ?? throw new InvalidDataException("OrderService boş bir yanıt döndürdü.");
    }
}
