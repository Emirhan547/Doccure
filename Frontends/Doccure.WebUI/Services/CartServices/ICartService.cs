using Doccure.WebUI.Dtos.CartDtos;

namespace Doccure.WebUI.Services.CartServices;

public interface ICartService
{
    Task<List<CartItemDto>> GetMyCartAsync(CancellationToken cancellationToken = default);
    Task AddItemAsync(int productId, int quantity, CancellationToken cancellationToken = default);
    Task RemoveItemAsync(int productId, CancellationToken cancellationToken = default);
    Task ClearAsync(CancellationToken cancellationToken = default);
    Task CheckoutAsync(string blockNo, string floorNo, string roomNo, CancellationToken cancellationToken = default);
}
