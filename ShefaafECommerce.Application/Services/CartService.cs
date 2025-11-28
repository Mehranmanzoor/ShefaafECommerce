using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ShefaafECommerce.Application.DTOs.Cart;
using ShefaafECommerce.Application.Interfaces;
using ShefaafECommerce.Domain.Entities;
using ShefaafECommerce.Infrastructure.Data;

namespace ShefaafECommerce.Application.Services
{
    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public CartService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CartResponseDto> GetCartAsync(Guid userId)
        {
            var cartItems = await _context.CartItems
                .Include(ci => ci.Product)
                .ThenInclude(p => p.Images)
                .Where(ci => ci.UserId == userId)
                .ToListAsync();

            var itemDtos = cartItems.Select(ci => new CartItemResponseDto
            {
                Id = ci.Id,
                ProductId = ci.ProductId,
                ProductName = ci.Product.Name,
                ProductImage = ci.Product.Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl ?? 
                              ci.Product.Images.FirstOrDefault()?.ImageUrl,
                Price = ci.Product.Price,
                Quantity = ci.Quantity,
                Total = ci.Product.Price * ci.Quantity,
                AvailableStock = ci.Product.Stock
            }).ToList();

            return new CartResponseDto
            {
                Items = itemDtos,
                SubTotal = itemDtos.Sum(i => i.Total),
                TotalItems = itemDtos.Sum(i => i.Quantity)
            };
        }

        public async Task<CartItemResponseDto> AddToCartAsync(Guid userId, AddToCartDto dto)
        {
            var product = await _context.Products
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == dto.ProductId);

            if (product == null)
                throw new Exception("Product not found");

            if (!product.IsActive)
                throw new Exception("Product is not available");

            if (product.Stock < dto.Quantity)
                throw new Exception("Insufficient stock");

            var existingCartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.UserId == userId && ci.ProductId == dto.ProductId);

            if (existingCartItem != null)
            {
                existingCartItem.Quantity += dto.Quantity;
                
                if (existingCartItem.Quantity > product.Stock)
                    throw new Exception("Insufficient stock");
            }
            else
            {
                existingCartItem = new CartItem
                {
                    UserId = userId,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    PriceAtAdd = product.Price
                };

                _context.CartItems.Add(existingCartItem);
            }

            await _context.SaveChangesAsync();

            return new CartItemResponseDto
            {
                Id = existingCartItem.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                ProductImage = product.Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl ?? 
                              product.Images.FirstOrDefault()?.ImageUrl,
                Price = product.Price,
                Quantity = existingCartItem.Quantity,
                Total = product.Price * existingCartItem.Quantity,
                AvailableStock = product.Stock
            };
        }

        public async Task<CartItemResponseDto> UpdateCartItemAsync(Guid userId, Guid cartItemId, int quantity)
        {
            var cartItem = await _context.CartItems
                .Include(ci => ci.Product)
                .ThenInclude(p => p.Images)
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.UserId == userId);

            if (cartItem == null)
                throw new Exception("Cart item not found");

            if (quantity <= 0)
                throw new Exception("Quantity must be greater than 0");

            if (quantity > cartItem.Product.Stock)
                throw new Exception("Insufficient stock");

            cartItem.Quantity = quantity;
            await _context.SaveChangesAsync();

            return new CartItemResponseDto
            {
                Id = cartItem.Id,
                ProductId = cartItem.Product.Id,
                ProductName = cartItem.Product.Name,
                ProductImage = cartItem.Product.Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl ?? 
                              cartItem.Product.Images.FirstOrDefault()?.ImageUrl,
                Price = cartItem.Product.Price,
                Quantity = cartItem.Quantity,
                Total = cartItem.Product.Price * cartItem.Quantity,
                AvailableStock = cartItem.Product.Stock
            };
        }

        public async Task<bool> RemoveFromCartAsync(Guid userId, Guid cartItemId)
        {
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.UserId == userId);

            if (cartItem == null)
                return false;

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ClearCartAsync(Guid userId)
        {
            var cartItems = await _context.CartItems
                .Where(ci => ci.UserId == userId)
                .ToListAsync();

            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
