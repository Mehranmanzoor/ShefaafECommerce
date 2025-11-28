using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShefaafECommerce.Application.DTOs.Order;
using ShefaafECommerce.Application.Interfaces;
using ShefaafECommerce.Domain.Enums;

namespace ShefaafECommerce.API.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/orders")]
    public class AdminOrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public AdminOrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<ActionResult> GetOrders(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] OrderStatus? status = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            var orders = await _orderService.GetAllOrdersAsync(page, pageSize, status, fromDate, toDate);
            return Ok(orders);
        }

        [HttpPatch("{orderId}/status")]
        public async Task<ActionResult> UpdateOrderStatus(Guid orderId, [FromBody] UpdateOrderStatusDto dto)
        {
            await _orderService.UpdateOrderStatusAsync(orderId, dto.Status);
            return Ok(new { message = "Order status updated successfully" });
        }
    }
}
