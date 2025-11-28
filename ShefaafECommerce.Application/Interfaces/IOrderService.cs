using ShefaafECommerce.Application.DTOs.Order;
using ShefaafECommerce.Domain.Enums;

namespace ShefaafECommerce.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponseDto> PlaceOrderAsync(Guid userId, PlaceOrderDto dto);
        Task<List<OrderResponseDto>> GetUserOrdersAsync(Guid userId);
        Task<OrderResponseDto> GetOrderByIdAsync(Guid userId, Guid orderId);
        Task<PaginatedResponseDto<OrderResponseDto>> GetAllOrdersAsync(int page, int pageSize, OrderStatus? status = null, DateTime? fromDate = null, DateTime? toDate = null);
        Task<bool> UpdateOrderStatusAsync(Guid orderId, OrderStatus status);
    }
}
