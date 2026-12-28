using Doccure.OrderService.Dtos.OrderDetailDto;

namespace Doccure.OrderService.Dtos.OrderDtos
{
    public class CreateOrderDto
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public string BlockNo { get; set; }
        public string FloorNo { get; set; }
        public string RoomNo { get; set; }
        public decimal TotalPrice { get; set; }
        public long CartVersion { get; set; }
        public List<CreateOrderDetailDto> OrderDetails { get; set; }
    }
}
