using Doccure.Caching;
using Doccure.MarketService.Context;
using Doccure.MarketService.Dtos.ProductDtos;
using Doccure.MarketService.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Doccure.MarketService.Services.ProductServices;

public sealed class ProductService : IProductService
{
    private const string AllProductsCacheKey = "market:products:all:v1";
    private readonly MarketContext _context;
    private readonly IDoccureCache _cache;
    private readonly TimeSpan _cacheTtl;

    public ProductService(
        MarketContext context,
        IDoccureCache cache,
        IConfiguration configuration)
    {
        _context = context;
        _cache = cache;
        _cacheTtl = TimeSpan.FromMinutes(
            Math.Clamp(configuration.GetValue("CacheSettings:ProductTtlMinutes", 5), 1, 60));
    }

    public Task<List<ResultProductDto>> GetAllProductAsync() =>
        _cache.GetOrCreateAsync(
            AllProductsCacheKey,
            async cancellationToken =>
            {
                var values = await _context.Products.AsNoTracking()
                    .ToListAsync(cancellationToken);
                return values.Adapt<List<ResultProductDto>>();
            },
            _cacheTtl);

    public async Task<GetByIdProductDto?> GetByIdProductAsync(int id)
    {
        var cacheKey = $"market:products:{id}:v1";
        var cachedValue = await _cache.GetAsync<GetByIdProductDto>(cacheKey);
        if (cachedValue is not null)
        {
            return cachedValue;
        }

        var value = await _context.Products.AsNoTracking()
            .FirstOrDefaultAsync(x => x.ProductId == id);
        if (value is null)
        {
            return null;
        }

        var result = value.Adapt<GetByIdProductDto>();
        await _cache.SetAsync(cacheKey, result, _cacheTtl);
        return result;
    }

    public async Task CreateProductAsync(CreateProductDto createProductDto)
    {
        var value = createProductDto.Adapt<Product>();
        _context.Products.Add(value);
        await _context.SaveChangesAsync();
        await _cache.RemoveAsync(AllProductsCacheKey);
    }

    public async Task UpdateProductAsync(UpdateProductDto updateProductDto)
    {
        var value = updateProductDto.Adapt<Product>();
        _context.Products.Update(value);
        await _context.SaveChangesAsync();
        await InvalidateProductCacheAsync(updateProductDto.ProductId);
    }

    public async Task DeleteProductAsync(int id)
    {
        var value = await _context.Products.FindAsync(id);
        if (value is null) return;

        _context.Products.Remove(value);
        await _context.SaveChangesAsync();
        await InvalidateProductCacheAsync(id);
    }

    private async Task InvalidateProductCacheAsync(int id)
    {
        await _cache.RemoveAsync(AllProductsCacheKey);
        await _cache.RemoveAsync($"market:products:{id}:v1");
    }
}
