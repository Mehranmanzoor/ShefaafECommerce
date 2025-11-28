using ShefaafECommerce.Domain.Enums;

namespace ShefaafECommerce.Application.DTOs.Order
{
  
    public class OrderItemResponseDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ?ProductName { get; set; }
        public string ?ProductSku { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
    }

}
