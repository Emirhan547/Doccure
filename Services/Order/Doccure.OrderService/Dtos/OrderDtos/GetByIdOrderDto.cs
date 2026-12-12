using Doccure.OrderService.Dtos.OrderDetailDto;

namespace Doccure.OrderService.Dtos.OrderDtos;

public sealed record GetByIdOrderDto(int OrderId,
                                    int PatientId,
                                    string PatientName,
                                    string BlockNo,
                                    string FloorNo,
                                    string RoomNo,
                                    decimal TotalPrice,
                                    DateTime OrderDate,
                                    string Status,
                                    List<ResultOrderDetailDto> OrderDetails);
    
