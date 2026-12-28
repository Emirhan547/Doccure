using System.Net.Http.Headers;
using System.Net.Http.Json;
using Doccure.MarketService.Context;
using Doccure.MarketService.Dtos.OrderDtos;
using Doccure.MarketService.Services.CartServices;
using Microsoft.EntityFrameworkCore;

namespace Doccure.MarketService.Services.CheckoutServices;

public class CheckoutService(
    ICartService cartService,
    MarketContext marketContext,
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor,
    IConfiguration configuration) : ICheckoutService
{
    public async Task<bool> CheckoutAsync(
        int patientId,
        string patientName,
        string blockNo,
        string floorNo,
        string roomNo,
        CancellationToken cancellationToken = default)
    {
        var cartVersion = await cartService.GetCartVersionAsync(patientId);
        var cartItems = await cartService.GetCartAsync(patientId);
        if (cartItems.Count == 0)
        {
            return false;
        }

        if (cartItems.Any(item => item.Quantity is < 1 or > 100))
        {
            throw new ArgumentException("Cart contains an invalid quantity.");
        }

        // Re-read prices and product names at checkout. Redis cart data is not authoritative.
        var productIds = cartItems.Select(x => x.ProductId).Distinct().ToArray();
        var products = await marketContext.Products
            .AsNoTracking()
            .Where(product => productIds.Contains(product.ProductId) && product.Status)
            .ToDictionaryAsync(product => product.ProductId, cancellationToken);

        if (products.Count != productIds.Length)
        {
            throw new KeyNotFoundException("One or more cart products are no longer available.");
        }

        var orderDetails = cartItems.Select(item =>
        {
            var product = products[item.ProductId];
            return new CreateOrderDetailDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                UnitPrice = product.Price,
                Quantity = item.Quantity,
                TotalPrice = product.Price * item.Quantity
            };
        }).ToList();

        var createOrderDto = new CreateOrderDto
        {
            PatientId = patientId,
            PatientName = patientName,
            BlockNo = blockNo,
            FloorNo = floorNo,
            RoomNo = roomNo,
            TotalPrice = orderDetails.Sum(x => x.TotalPrice),
            CartVersion = cartVersion,
            OrderDetails = orderDetails
        };

        var internalServiceApiKey = configuration["InternalService:ApiKey"];
        if (string.IsNullOrWhiteSpace(internalServiceApiKey))
        {
            throw new InvalidOperationException("InternalService:ApiKey is not configured for MarketService.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, "api/orders")
        {
            Content = JsonContent.Create(createOrderDto)
        };
        request.Headers.Add("X-Doccure-Service-Key", internalServiceApiKey);

        var authorizationHeader = httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(authorizationHeader) ||
            !AuthenticationHeaderValue.TryParse(authorizationHeader, out var authorization))
        {
            throw new UnauthorizedAccessException("A valid user access token is required for checkout.");
        }

        request.Headers.Authorization = authorization;

        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return false;
        }

        // OrderService persists an OrderPlaced outbox event in the same database
        // transaction as the order. MarketService clears Redis after consuming it.
        return true;
    }
}
