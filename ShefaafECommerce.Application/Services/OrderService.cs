using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ShefaafECommerce.Application.DTOs.Admin;
using ShefaafECommerce.Application.DTOs.Order;
using ShefaafECommerce.Application.Interfaces;
using ShefaafECommerce.Domain.Entities;
using ShefaafECommerce.Domain.Enums;
using ShefaafECommerce.Infrastructure.Data;

namespace ShefaafECommerce.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IMailService _mailService;

        public OrderService(ApplicationDbContext context, IMapper mapper, IMailService mailService)
        {
            _context = context;
            _mapper = mapper;
            _mailService = mailService;
        }

        public async Task<OrderResponseDto> PlaceOrderAsync(Guid userId, PlaceOrderDto dto)
        {
            var cartItems = await _context.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.UserId == userId)
                .ToListAsync();

            if (!cartItems.Any())
                throw new Exception("Cart is empty");

            // Validate stock
            foreach (var cartItem in cartItems)
            {
                if (cartItem.Product.Stock < cartItem.Quantity)
                    throw new Exception($"Insufficient stock for {cartItem.Product.Name}");
            }

            var order = new Order
            {
                UserId = userId,
                ShippingAddress = dto.ShippingAddress,
                ShippingCity = dto.ShippingCity,
                ShippingState = dto.ShippingState,
                ShippingPostalCode = dto.ShippingPostalCode,
                CustomerName = dto.CustomerName,
                CustomerEmail = dto.CustomerEmail,
                CustomerPhone = dto.CustomerPhone,
                Notes = dto.Notes
            };

            decimal subTotal = 0;
            var orderItems = new List<OrderItem>();

            foreach (var cartItem in cartItems)
            {
                var orderItem = new OrderItem
                {
                    ProductId = cartItem.ProductId,
                    ProductName = cartItem.Product.Name,
                    ProductSku = cartItem.Product.Sku,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.Product.Price,
                    Total = cartItem.Product.Price * cartItem.Quantity
                };

                orderItems.Add(orderItem);
                subTotal += orderItem.Total;

                // Reduce stock
                cartItem.Product.Stock -= cartItem.Quantity;
            }

            order.SubTotal = subTotal;
            order.ShippingCost = 50; // Fixed shipping cost (can be dynamic)
            order.Tax = subTotal * 0.05m; // 5% tax
            order.Total = subTotal + order.ShippingCost + order.Tax;

            order.OrderItems = orderItems;

            _context.Orders.Add(order);
            _context.CartItems.RemoveRange(cartItems);

            await _context.SaveChangesAsync();

            await _mailService.SendOrderConfirmationEmailAsync(order.CustomerEmail, order.OrderNumber, order.Total);

            return await GetOrderByIdAsync(userId, order.Id);
        }

        public async Task<List<OrderResponseDto>> GetUserOrdersAsync(Guid userId)
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<OrderResponseDto>>(orders);
        }

        public async Task<OrderResponseDto> GetOrderByIdAsync(Guid userId, Guid orderId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            if (order == null)
                throw new Exception("Order not found");

            return _mapper.Map<OrderResponseDto>(order);
        }

        public async Task<PaginatedResponseDto<OrderResponseDto>> GetAllOrdersAsync(int page, int pageSize, OrderStatus? status = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.User)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(o => o.Status == status.Value);
            }

            if (fromDate.HasValue)
            {
                query = query.Where(o => o.CreatedAt >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(o => o.CreatedAt <= toDate.Value);
            }

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var orders = await query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var orderDtos = _mapper.Map<List<OrderResponseDto>>(orders);

            return new PaginatedResponseDto<OrderResponseDto>
            {
                Data = orderDtos,
                Page = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                HasNextPage = page < totalPages,
                HasPreviousPage = page > 1
            };
        }

        public async Task<bool> UpdateOrderStatusAsync(Guid orderId, OrderStatus status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
                return false;

            order.Status = status;

            if (status == OrderStatus.Shipped)
            {
                order.ShippedAt = DateTime.UtcNow;
            }
            else if (status == OrderStatus.Delivered)
            {
                order.DeliveredAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
