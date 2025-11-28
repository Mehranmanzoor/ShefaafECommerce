using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShefaafECommerce.Application.Interfaces;

namespace ShefaafECommerce.API.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/analytics")]
    public class AdminAnalyticsController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminAnalyticsController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("summary")]
        public async Task<ActionResult> GetSummary()
        {
            var summary = await _adminService.GetDashboardSummaryAsync();
            return Ok(summary);
        }

        [HttpGet("top-products")]
        public async Task<ActionResult> GetTopProducts([FromQuery] int count = 10)
        {
            var products = await _adminService.GetTopProductsAsync(count);
            return Ok(products);
        }

        [HttpGet("monthly-sales")]
        public async Task<ActionResult> GetMonthlySales([FromQuery] int months = 12)
        {
            var sales = await _adminService.GetMonthlySalesAsync(months);
            return Ok(sales);
        }
    }
}
