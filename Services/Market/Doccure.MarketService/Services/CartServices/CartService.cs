using System.Text.Json;
using Doccure.MarketService.Context;
using Doccure.MarketService.Dtos.CartDtos;
using Doccure.MarketService.Services.RedisServices;
using Microsoft.EntityFrameworkCore;

namespace Doccure.MarketService.Services.CartServices;

public sealed class CartService(IRedisService redisService, MarketContext marketContext) : ICartService
{
    private const int MaxConcurrentUpdateAttempts = 5;

    public async Task AddItemToCartAsync(int patientId, CartItemDto item)
    {
        if (item.Quantity is < 1 or > 100)
        {
            throw new ArgumentException("Cart quantity must be between 1 and 100.");
        }

        // Product name and price are always loaded from the trusted catalog.
        // Values submitted by the client are deliberately ignored.
        var product = await marketContext.Products
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.ProductId == item.ProductId && x.Status);

        if (product is null)
        {
            throw new KeyNotFoundException($"Active product '{item.ProductId}' was not found.");
        }

        var cartKey = GetCartKey(patientId);
        var versionKey = GetVersionKey(patientId);

        for (var attempt = 0; attempt < MaxConcurrentUpdateAttempts; attempt++)
        {
            var expectedVersion = await GetCartVersionAsync(patientId);
            var cartItems = await GetCartAsync(patientId);
            var existingItem = cartItems.FirstOrDefault(x => x.ProductId == product.ProductId);

            if (existingItem is not null)
            {
                existingItem.Quantity += item.Quantity;
                existingItem.ProductName = product.ProductName;
                existingItem.Price = product.Price;
            }
            else
            {
                cartItems.Add(new CartItemDto
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Price = product.Price,
                    Quantity = item.Quantity
                });
            }

            if (cartItems.Any(x => x.Quantity > 100))
            {
                throw new ArgumentException("A cart item cannot exceed 100 units.");
            }

            var updated = await redisService.TryUpdateCartAsync(
                cartKey,
                versionKey,
                expectedVersion,
                JsonSerializer.Serialize(cartItems));

            if (updated)
            {
                return;
            }
        }

        throw new InvalidOperationException(
            "The cart is being updated by another request. Please retry the operation.");
    }

    public async Task<List<CartItemDto>> GetCartAsync(int patientId)
    {
        var cartJson = await redisService.GetValueAsync(GetCartKey(patientId));
        if (string.IsNullOrWhiteSpace(cartJson))
        {
            return new List<CartItemDto>();
        }

        return JsonSerializer.Deserialize<List<CartItemDto>>(cartJson) ?? new List<CartItemDto>();
    }

    public async Task RemoveItemAsync(int patientId, int productId)
    {
        var cartKey = GetCartKey(patientId);
        var versionKey = GetVersionKey(patientId);

        for (var attempt = 0; attempt < MaxConcurrentUpdateAttempts; attempt++)
        {
            var expectedVersion = await GetCartVersionAsync(patientId);
            var cartItems = await GetCartAsync(patientId);
            var itemToRemove = cartItems.FirstOrDefault(x => x.ProductId == productId);

            if (itemToRemove is null)
            {
                return;
            }

            cartItems.Remove(itemToRemove);
            var updated = await redisService.TryUpdateCartAsync(
                cartKey,
                versionKey,
                expectedVersion,
                JsonSerializer.Serialize(cartItems));

            if (updated)
            {
                return;
            }
        }

        throw new InvalidOperationException(
            "The cart is being updated by another request. Please retry the operation.");
    }

    public async Task ClearCartAsync(int patientId)
    {
        var cartKey = GetCartKey(patientId);
        var versionKey = GetVersionKey(patientId);

        for (var attempt = 0; attempt < MaxConcurrentUpdateAttempts; attempt++)
        {
            var expectedVersion = await GetCartVersionAsync(patientId);
            var updated = await redisService.TryUpdateCartAsync(
                cartKey,
                versionKey,
                expectedVersion,
                "[]");

            if (updated)
            {
                return;
            }
        }

        throw new InvalidOperationException(
            "The cart is being updated by another request. Please retry the operation.");
    }

    public async Task<long> GetCartVersionAsync(int patientId)
    {
        var rawVersion = await redisService.GetValueAsync(GetVersionKey(patientId));
        return long.TryParse(rawVersion, out var version) ? version : 0;
    }

    public Task<bool> ClearCartIfVersionMatchesAsync(int patientId, long expectedVersion)
    {
        return redisService.CompareAndDeleteAsync(
            GetVersionKey(patientId),
            expectedVersion,
            GetCartKey(patientId));
    }

    private static string GetCartKey(int patientId) => $"cart:{patientId}";

    private static string GetVersionKey(int patientId) => $"cart-version:{patientId}";
}
