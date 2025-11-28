namespace ShefaafECommerce.Application.DTOs.Cart
{
    public class CartResponseDto
    {
        public List<CartItemResponseDto>? Items { get; set; }
        public decimal SubTotal { get; set; }
        public int TotalItems { get; set; }
    }
}

