using System.Net.Http.Json;
using System.Text.Json;
using Doccure.WebUI.Dtos.CartDtos;
using Doccure.WebUI.Infrastructure.Http;
using Doccure.WebUI.Services.PatientServices;

namespace Doccure.WebUI.Services.CartServices;

public sealed class CartService(HttpClient httpClient, IPatientService patientService) : ICartService
{
    public async Task<List<CartItemDto>> GetMyCartAsync(CancellationToken cancellationToken = default)
    {
        var patientId = await patientService.GetMyMarketPatientIdAsync(cancellationToken);
        using var response = await httpClient.GetAsync($"api/carts/{patientId}", cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<CartItemDto>>(cancellationToken: cancellationToken) ?? [];
    }

    public async Task AddItemAsync(int productId, int quantity, CancellationToken cancellationToken = default)
    {
        if (productId <= 0) throw new ArgumentOutOfRangeException(nameof(productId));
        if (quantity is < 1 or > 100) throw new ArgumentOutOfRangeException(nameof(quantity), "Adet 1 ile 100 arasında olmalıdır.");

        var patientId = await patientService.GetMyMarketPatientIdAsync(cancellationToken);
        // MarketService deliberately reloads the authoritative name and price from its catalog.
        var payload = new CartItemDto { ProductId = productId, Quantity = quantity, ProductName = string.Empty, Price = 0m };
        using var response = await httpClient.PostAsJsonAsync(
            $"api/carts/add?patientId={patientId}", payload, cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
    }

    public async Task RemoveItemAsync(int productId, CancellationToken cancellationToken = default)
    {
        var patientId = await patientService.GetMyMarketPatientIdAsync(cancellationToken);
        using var response = await httpClient.DeleteAsync($"api/carts/{patientId}/{productId}", cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
    }

    public async Task ClearAsync(CancellationToken cancellationToken = default)
    {
        var patientId = await patientService.GetMyMarketPatientIdAsync(cancellationToken);
        using var response = await httpClient.DeleteAsync($"api/carts/clear/{patientId}", cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
    }

    public async Task CheckoutAsync(
        string blockNo,
        string floorNo,
        string roomNo,
        CancellationToken cancellationToken = default)
    {
        // Fail early with a clear message if this Identity account has no linked PatientService profile.
        _ = await patientService.GetMyMarketPatientIdAsync(cancellationToken);

        var query = "?blockNo=" + Uri.EscapeDataString(blockNo) +
                    "&floorNo=" + Uri.EscapeDataString(floorNo) +
                    "&roomNo=" + Uri.EscapeDataString(roomNo);
        using var response = await httpClient.PostAsync("api/checkouts" + query, null, cancellationToken);
        await response.EnsureGatewaySuccessAsync(cancellationToken);
    }
}
