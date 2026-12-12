namespace Doccure.MarketService.Dtos.ProductDtos;

public sealed record CreateProductDto(string ProductName,
                                     decimal Price,
                                     string Category,
                                     string ImageUrl,
                                     bool Status);
   
