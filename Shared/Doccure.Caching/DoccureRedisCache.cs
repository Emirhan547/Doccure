using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Text.Json;

namespace Doccure.Caching;

internal sealed class DoccureRedisCache(
    IConnectionMultiplexer connectionMultiplexer,
    ILogger<DoccureRedisCache> logger) : IDoccureCache
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    private readonly IDatabase _database = connectionMultiplexer.GetDatabase();

    public async Task<T?> GetAsync<T>(
        string key,
        CancellationToken cancellationToken = default)
        where T : class
    {
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            var payload = await _database.StringGetAsync(key);
            if (!payload.HasValue)
            {
                return null;
            }

            try
            {
                return JsonSerializer.Deserialize<T>(payload.ToString(), JsonOptions);
            }
            catch (JsonException exception)
            {
                logger.LogWarning(exception, "Invalid cached payload for key {CacheKey}. The entry will be ignored.", key);
                await TryRemoveInvalidEntryAsync(key);
                return null;
            }
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Redis read failed for cache key {CacheKey}. Falling back to the source.", key);
            return null;
        }
    }

    public async Task SetAsync<T>(
        string key,
        T value,
        TimeSpan absoluteExpiration,
        CancellationToken cancellationToken = default)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(value);
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            var payload = JsonSerializer.Serialize(value, JsonOptions);
            await _database.StringSetAsync(key, payload, absoluteExpiration);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Redis write failed for cache key {CacheKey}.", key);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            await _database.KeyDeleteAsync(key);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            // Entries have a short absolute TTL, so a transient Redis outage
            // cannot leave stale data cached indefinitely.
            logger.LogWarning(exception, "Redis invalidation failed for cache key {CacheKey}.", key);
        }
    }

    public async Task<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan absoluteExpiration,
        CancellationToken cancellationToken = default)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(factory);

        var cachedValue = await GetAsync<T>(key, cancellationToken);
        if (cachedValue is not null)
        {
            return cachedValue;
        }

        var sourceValue = await factory(cancellationToken);
        if (sourceValue is not null)
        {
            await SetAsync(key, sourceValue, absoluteExpiration, cancellationToken);
        }

        return sourceValue;
    }

    private async Task TryRemoveInvalidEntryAsync(string key)
    {
        try
        {
            await _database.KeyDeleteAsync(key);
        }
        catch (Exception exception)
        {
            logger.LogDebug(exception, "Could not remove invalid cache entry {CacheKey}.", key);
        }
    }
}
