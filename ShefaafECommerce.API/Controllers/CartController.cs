using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShefaafECommerce.Application.DTOs.Cart;
using ShefaafECommerce.Application.Interfaces;
using System.Security.Claims;

namespace ShefaafECommerce.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        private Guid GetUserId() => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

        [HttpGet]
        public async Task<ActionResult<CartResponseDto>> GetCart()
        {
            var cart = await _cartService.GetCartAsync(GetUserId());
            return Ok(cart);
        }

        [HttpPost("items")]
        public async Task<ActionResult<CartItemResponseDto>> AddToCart([FromBody] AddToCartDto dto)
        {
            var cartItem = await _cartService.AddToCartAsync(GetUserId(), dto);
            return Ok(cartItem);
        }

        [HttpPut("items/{cartItemId}")]
        public async Task<ActionResult<CartItemResponseDto>> UpdateCartItem(Guid cartItemId, [FromBody] int quantity)
        {
            var cartItem = await _cartService.UpdateCartItemAsync(GetUserId(), cartItemId, quantity);
            return Ok(cartItem);
        }

        [HttpDelete("items/{cartItemId}")]
        public async Task<ActionResult> RemoveFromCart(Guid cartItemId)
        {
            await _cartService.RemoveFromCartAsync(GetUserId(), cartItemId);
            return Ok(new { message = "Item removed from cart" });
        }

        [HttpDelete]
        public async Task<ActionResult> ClearCart()
        {
            await _cartService.ClearCartAsync(GetUserId());
            return Ok(new { message = "Cart cleared" });
        }
    }
}
