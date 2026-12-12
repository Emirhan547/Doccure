using Doccure.ReviewService.Dtos.ReviewDtos;
using Doccure.ReviewService.Entities;
using Doccure.ReviewService.Settings;
using Mapster;
using MongoDB.Driver;

namespace Doccure.ReviewService.Services.ReviewServices;

public class ReviewService:IReviewService
{
    private readonly IMongoCollection<Review> _reviewCollection;
   
    public ReviewService(IDatabaseSettings _settings)
    {
        var client = new MongoClient(_settings.ConnectionString);
        var database = client.GetDatabase(_settings.DatabaseName);
        _reviewCollection = database.GetCollection<Review>(_settings.ReviewCollectionName);
    }

    public async Task CreateAsync(CreateReviewDto dto)
    {
        var entity = dto.Adapt<Review>();
        await _reviewCollection.InsertOneAsync(entity);
    }
    public async Task DeleteAsync(string id)
    {
        await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
    }
    public async Task<List<ResultReviewDto>> GetAllAsync()
    {
        var values = await _reviewCollection.Find(x => true).ToListAsync();
        return values.Adapt<List<ResultReviewDto>>();
    }
    public async Task<GetByIdReviewDto> GetByIdAsync(string id)
    {
        var value = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
        return value.Adapt<GetByIdReviewDto>();
    }
}
