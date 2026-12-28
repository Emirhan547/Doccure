using System.ComponentModel.DataAnnotations;

namespace Doccure.WebUI.Dtos.ProductDtos;

public sealed class UpdateProductDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Required, StringLength(150)]
    public string ProductName { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal Price { get; set; }

    [Required, StringLength(100)]
    public string Category { get; set; } = string.Empty;

    [Required, StringLength(1000)]
    public string ImageUrl { get; set; } = string.Empty;

    public bool Status { get; set; }
}
