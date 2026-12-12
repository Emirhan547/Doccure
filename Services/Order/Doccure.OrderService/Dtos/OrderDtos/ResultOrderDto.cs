namespace Doccure.OrderService.Dtos.OrderDtos;

public sealed record ResultOrderDto(int OrderId,
                                   int PatientId,
                                   string PatientName,
                                   string BlockNo,
                                   string FloorNo,
                                   string RoomNo,
                                   decimal TotalPrice,
                                   DateTime OrderDate,
                                   string Status);
    