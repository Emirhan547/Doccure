using Doccure.MarketService.Context;
using Doccure.MarketService.Dtos.ProductDtos;
using Doccure.MarketService.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Doccure.MarketService.Services.ProductServices
{
    public class ProductService(MarketContext _context) : IProductService
    {
        public async Task<List<ResultProductDto>> GetAllProductAsync()
        {
            var values = await _context.Products.ToListAsync();
            return values.Adapt<List<ResultProductDto>>();
        }
        public async Task<GetByIdProductDto> GetByIdProductAsync(int id)
        {
            var value = await _context.Products.FindAsync(id);
            return value.Adapt<GetByIdProductDto>();
        }
        public async Task CreateProductAsync(CreateProductDto createProductDto)
        {
            var value = createProductDto.Adapt<Product>();
            _context.Products.Add(value);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateProductAsync(UpdateProductDto updateProductDto)
        {
            var value = updateProductDto.Adapt<Product>();
            _context.Products.Update(value);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteProductAsync(int id)
        {
            var value = await _context.Products.FindAsync(id);

            if (value != null)
            {
                _context.Products.Remove(value);
                await _context.SaveChangesAsync();
            }
        }
    }
}
