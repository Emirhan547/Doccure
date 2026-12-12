namespace Doccure.MarketService.Dtos.ProductDtos;

    public sealed record GetByIdProductDto(int ProductId,
                                           string ProductName,
                                           decimal Price,
                                           string Category,
                                           string ImageUrl,
                                           bool Status);
   