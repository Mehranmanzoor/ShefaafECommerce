using ShefaafECommerce.Domain.Enums;

namespace ShefaafECommerce.Application.DTOs.Order

{
    public class UpdateOrderStatusDto
    {
        public OrderStatus Status { get; set; }
    }
}
