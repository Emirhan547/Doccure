using System.Net.Http.Headers;
using System.Net.Http.Json;
using Doccure.MarketService.Dtos.OrderDtos;
using Doccure.MarketService.Services.CartServices;

namespace Doccure.MarketService.Services.CheckoutServices
{
    public class CheckoutService(ICartService _cartService, HttpClient _httpClient, IHttpContextAccessor _httpContextAccessor) : ICheckoutService
    {
        public async Task<bool> CheckoutAsync(int patientId, string patientName, string blockNo, string floorNo, string roomNo)
        {
            var cartItems = await _cartService.GetCartAsync(patientId);

            if (cartItems == null || !cartItems.Any())
            {
                return false;
            }

            var orderDetails = cartItems.Select(x =>
                new CreateOrderDetailDto
                {
                    ProductId = x.ProductId,
                    ProductName = x.ProductName,
                    UnitPrice = x.Price,
                    Quantity = x.Quantity,
                    TotalPrice = x.Price * x.Quantity
                }).ToList();

            var createOrderDto = new CreateOrderDto
            {
                PatientId = patientId,
                PatientName = patientName,
                BlockNo = blockNo,
                FloorNo = floorNo,
                RoomNo = roomNo,

                TotalPrice = orderDetails.Sum(x => x.TotalPrice),
                OrderDetails = orderDetails
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, "api/orders")
            {
                Content = JsonContent.Create(createOrderDto)
            };

            var authorizationHeader = _httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
            if (!string.IsNullOrWhiteSpace(authorizationHeader) &&
                AuthenticationHeaderValue.TryParse(authorizationHeader, out var authorization))
            {
                request.Headers.Authorization = authorization;
            }

            using var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            await _cartService.ClearCartAsync(patientId);

            return true;
        }
    }
}
