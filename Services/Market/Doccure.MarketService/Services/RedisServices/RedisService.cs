using StackExchange.Redis;

namespace Doccure.MarketService.Services.RedisServices;

public class RedisService : IRedisService
{
    private readonly IDatabase _database;

    public RedisService(IConnectionMultiplexer connectionMultiplexer)
    {
        _database = connectionMultiplexer.GetDatabase();
    }

    public async Task DeleteKeyAsync(string key)
    {
        await _database.KeyDeleteAsync(key);
    }

    public async Task<string> GetValueAsync(string key)
    {
        var value = await _database.StringGetAsync(key);
        return value.HasValue ? value.ToString() : string.Empty;
    }

    public async Task SetValueAsync(string key, string value)
    {
        await _database.StringSetAsync(key, value);
    }
}
