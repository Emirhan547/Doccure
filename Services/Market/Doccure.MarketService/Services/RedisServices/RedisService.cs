using System.Globalization;
using StackExchange.Redis;

namespace Doccure.MarketService.Services.RedisServices;

public sealed class RedisService(IConnectionMultiplexer connectionMultiplexer) : IRedisService
{
    private readonly IDatabase _database = connectionMultiplexer.GetDatabase();

    public async Task<string> GetValueAsync(string key)
    {
        var value = await _database.StringGetAsync(key);
        return value.HasValue ? value.ToString() : string.Empty;
    }

    public async Task<bool> TryUpdateCartAsync(
        string cartKey,
        string versionKey,
        long expectedVersion,
        string cartJson)
    {
        var transaction = _database.CreateTransaction();
        if (expectedVersion == 0)
        {
            // Version keys are created by the first successful cart mutation.
            transaction.AddCondition(Condition.KeyNotExists(versionKey));
        }
        else
        {
            transaction.AddCondition(Condition.StringEqual(
                versionKey,
                expectedVersion.ToString(CultureInfo.InvariantCulture)));
        }

        var writeTask = transaction.StringSetAsync(cartKey, cartJson);
        var incrementTask = transaction.StringIncrementAsync(versionKey);
        var committed = await transaction.ExecuteAsync();
        if (!committed)
        {
            return false;
        }

        await Task.WhenAll(writeTask, incrementTask);
        return true;
    }

    public async Task<bool> CompareAndDeleteAsync(
        string versionKey,
        long expectedVersion,
        string valueKey)
    {
        const string script = """
            local current = redis.call('GET', KEYS[1])
            if ( (not current and tonumber(ARGV[1]) == 0) or
                 (current and tonumber(current) == tonumber(ARGV[1])) ) then
                redis.call('DEL', KEYS[2])
                redis.call('INCR', KEYS[1])
                return 1
            end
            return 0
            """;

        var result = await _database.ScriptEvaluateAsync(
            script,
            [versionKey, valueKey],
            [expectedVersion]);

        return (long)result == 1;
    }
}
