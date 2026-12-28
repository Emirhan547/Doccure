using Doccure.BranchService.Dtos;
using Doccure.BranchService.Entities;
using Doccure.BranchService.Settings;
using Doccure.Caching;
using Mapster;
using MongoDB.Driver;

namespace Doccure.BranchService.Services;

public sealed class BranchService : IBranchService
{
    private const string AllBranchesCacheKey = "branches:all:v1";
    private readonly IMongoCollection<Branch> _branchCollection;
    private readonly IDoccureCache _cache;
    private readonly TimeSpan _cacheTtl;

    public BranchService(IDatabaseSettings settings,IMongoClient mongoClient,IDoccureCache cache,IConfiguration configuration)
    {
        var database = mongoClient.GetDatabase(settings.DatabaseName);
        _branchCollection = database.GetCollection<Branch>(settings.BranchCollectionName);
        _cache = cache;
        _cacheTtl = TimeSpan.FromMinutes(Math.Clamp(configuration.GetValue("CacheSettings:DefaultTtlMinutes", 5), 1, 60));
    }

    public async Task CreateAsync(CreateBranchDto dto)
    {
        var entity = dto.Adapt<Branch>();
        await _branchCollection.InsertOneAsync(entity);
        await _cache.RemoveAsync(AllBranchesCacheKey);
    }

    public async Task DeleteAsync(string id)
    {
        await _branchCollection.DeleteOneAsync(x => x.BranchId == id);
        await InvalidateAsync(id);
    }

    public Task<List<ResultBranchDto>> GetAllAsync() =>_cache.GetOrCreateAsync(AllBranchesCacheKey,
            async cancellationToken =>
            {
                var values = await _branchCollection.Find(x => true)
                    .ToListAsync(cancellationToken);
                return values.Adapt<List<ResultBranchDto>>();
            },
            _cacheTtl);

    public Task<GetBranchByIdDto> GetByIdAsync(string id) =>_cache.GetOrCreateAsync($"branches:{id}:v1",
            async cancellationToken =>
            {
                var value = await _branchCollection.Find(x => x.BranchId == id)
                    .FirstOrDefaultAsync(cancellationToken);
                if (value is null)
                    throw new KeyNotFoundException($"Branch '{id}' was not found.");
                return value.Adapt<GetBranchByIdDto>();
            },
            _cacheTtl);

    public async Task UpdateAsync(UpdateBranchDto dto)
    {
        var value = dto.Adapt<Branch>();
        await _branchCollection.ReplaceOneAsync(x => x.BranchId == dto.BranchId, value);
        await InvalidateAsync(dto.BranchId);
    }

    private async Task InvalidateAsync(string id)
    {
        await _cache.RemoveAsync(AllBranchesCacheKey);
        await _cache.RemoveAsync($"branches:{id}:v1");
    }
}
