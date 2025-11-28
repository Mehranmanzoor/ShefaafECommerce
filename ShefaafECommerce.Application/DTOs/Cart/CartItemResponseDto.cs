namespace ShefaafECommerce.Application.DTOs.Cart
{


    public class CartItemResponseDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ?ProductName { get; set; }
        public string ?ProductImage { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
        public int AvailableStock { get; set; }
    }


}