namespace Doccure.MarketService.Dtos.ProductDtos;

    public sealed record ResultProductDto(
        int ProductId,
        string ProductName,
        decimal Price,
        string Category,
        string ImageUrl);
    