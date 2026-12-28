using System.ComponentModel.DataAnnotations;
using Doccure.WebUI.Dtos.CartDtos;

namespace Doccure.WebUI.ViewModels.Cart;

public sealed class CheckoutViewModel
{
    [Required, StringLength(30)]
    [Display(Name = "Blok")]
    public string BlockNo { get; set; } = string.Empty;

    [Required, StringLength(20)]
    [Display(Name = "Kat")]
    public string FloorNo { get; set; } = string.Empty;

    [Required, StringLength(20)]
    [Display(Name = "Oda")]
    public string RoomNo { get; set; } = string.Empty;

    public List<CartItemDto> Items { get; set; } = [];
    public decimal TotalPrice => Items.Sum(item => item.Price * item.Quantity);
}
