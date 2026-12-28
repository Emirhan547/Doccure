using Doccure.WebUI.Dtos.CartDtos;

namespace Doccure.WebUI.ViewModels.Cart;

public sealed class CartViewModel
{
    public List<CartItemDto> Items { get; set; } = [];
    public decimal TotalPrice => Items.Sum(item => item.Price * item.Quantity);
}
