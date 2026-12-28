namespace Doccure.MarketService.Services.RedisServices;

public interface IRedisService
{
    Task<string> GetValueAsync(string key);

    /// <summary>
    /// Optimistically writes a cart value and increments its version in one
    /// Redis transaction, provided the version has not changed since it was read.
    /// </summary>
    Task<bool> TryUpdateCartAsync(
        string cartKey,
        string versionKey,
        long expectedVersion,
        string cartJson);

    /// <summary>Deletes the cart only when its current version matches the checkout snapshot.</summary>
    Task<bool> CompareAndDeleteAsync(string versionKey, long expectedVersion, string valueKey);
}
