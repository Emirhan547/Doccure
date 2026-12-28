using Doccure.WebUI.Dtos.ProductDtos;

namespace Doccure.WebUI.Services.ProductServices;

public interface IProductService
{
    Task<List<ResultProductDto>> GetAllProductsAsync();
    Task<GetByIdProductDto> GetProductByIdAsync(int id);
    Task CreateProductAsync(CreateProductDto createProductDto);
    Task UpdateProductAsync(UpdateProductDto updateProductDto);
    Task DeleteProductAsync(int id);
}
