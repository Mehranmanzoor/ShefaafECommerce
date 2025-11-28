using ShefaafECommerce.Application.DTOs.Cart;

namespace ShefaafECommerce.Application.Interfaces
{
    public interface ICartService
    {
        Task<CartResponseDto> GetCartAsync(Guid userId);
        Task<CartItemResponseDto> AddToCartAsync(Guid userId, AddToCartDto dto);
        Task<CartItemResponseDto> UpdateCartItemAsync(Guid userId, Guid cartItemId, int quantity);
        Task<bool> RemoveFromCartAsync(Guid userId, Guid cartItemId);
        Task<bool> ClearCartAsync(Guid userId);
    }
}
