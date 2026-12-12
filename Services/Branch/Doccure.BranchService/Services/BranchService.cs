using Doccure.BranchService.Dtos;
using Doccure.BranchService.Entities;
using Doccure.BranchService.Settings;
using Mapster;
using MongoDB.Driver;
using System.Xml;

namespace Doccure.BranchService.Services; 

public class BranchService : IBranchService
{
    private readonly IMongoCollection<Branch> _branchCollection;
   
    public BranchService(IDatabaseSettings settings)
    {
        var client = new MongoClient(settings.ConnectionString);
        var database = client.GetDatabase(settings.DatabaseName);
        _branchCollection = database.GetCollection<Branch>(settings.BranchCollectionName);
       
    }
    public async Task CreateAsync(CreateBranchDto dto)
    {
        var value =dto.Adapt<Branch>();
        await _branchCollection.InsertOneAsync(value);
    }
    public async Task DeleteAsync(string id)
    {
        await _branchCollection.DeleteOneAsync(x => x.BranchId == id);
    }
    public async Task<List<ResultBranchDto>> GetAllAsync()
    {
        var values = await _branchCollection.Find(x => true).ToListAsync();
        return values.Adapt<List<ResultBranchDto>>();
    }
    public async Task<GetBranchByIdDto> GetByIdAsync(string id)
    {
        var value = await _branchCollection.Find(x => x.BranchId == id).FirstOrDefaultAsync();
        return value.Adapt<GetBranchByIdDto>();
    }
    public async Task UpdateAsync(UpdateBranchDto dto)
    {
        var value = dto.Adapt<Branch>();
        await _branchCollection.FindOneAndReplaceAsync(x => x.BranchId == dto.BranchId, value);
    }
}