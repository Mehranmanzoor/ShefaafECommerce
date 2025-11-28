using ShefaafECommerce.Domain.Enums;

namespace ShefaafECommerce.Application.DTOs.Order
{
    public class PlaceOrderDto
    {
        public string ?ShippingAddress { get; set; }
        public string ?ShippingCity { get; set; }
        public string ?ShippingState { get; set; }
        public string ?ShippingPostalCode { get; set; }
        public string ?CustomerName { get; set; }
        public string ?CustomerEmail { get; set; }
        public string ?CustomerPhone { get; set; }
        public string ?Notes { get; set; }
    }
}