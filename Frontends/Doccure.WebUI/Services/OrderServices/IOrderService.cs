using Doccure.WebUI.Dtos.OrderDtos;

namespace Doccure.WebUI.Services.OrderServices;

public interface IOrderService
{
    Task<List<ResultOrderDto>> GetAllOrdersAsync(CancellationToken cancellationToken = default);
    Task<List<ResultOrderDto>> GetMyOrdersAsync(CancellationToken cancellationToken = default);
    Task<GetByIdOrderDto> GetByIdOrderAsync(int id, CancellationToken cancellationToken = default);
}
