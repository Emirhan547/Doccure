namespace Doccure.WebUI.Dtos.ProductDtos;

public sealed class GetByIdProductDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public bool Status { get; set; }
}
