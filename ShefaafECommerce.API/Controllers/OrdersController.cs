using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShefaafECommerce.Application.DTOs.Order;
using ShefaafECommerce.Application.Interfaces;
using System.Security.Claims;

namespace ShefaafECommerce.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        private Guid GetUserId() => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

        [HttpPost]
        public async Task<ActionResult<OrderResponseDto>> PlaceOrder([FromBody] PlaceOrderDto dto)
        {
            var order = await _orderService.PlaceOrderAsync(GetUserId(), dto);
            return Ok(order);
        }

        [HttpGet]
        public async Task<ActionResult> GetMyOrders()
        {
            var orders = await _orderService.GetUserOrdersAsync(GetUserId());
            return Ok(orders);
        }

        [HttpGet("{orderId}")]
        public async Task<ActionResult<OrderResponseDto>> GetOrder(Guid orderId)
        {
            var order = await _orderService.GetOrderByIdAsync(GetUserId(), orderId);
            return Ok(order);
        }
    }
}
