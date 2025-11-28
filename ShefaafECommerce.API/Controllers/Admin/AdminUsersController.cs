using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShefaafECommerce.Application.DTOs.Admin;
using ShefaafECommerce.Application.Interfaces;

namespace ShefaafECommerce.API.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/users")]
    public class AdminUsersController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminUsersController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet]
        public async Task<ActionResult> GetUsers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string search = null)
        {
            var users = await _adminService.GetAllUsersAsync(page, pageSize, search);
            return Ok(users);
        }

        [HttpPatch("{userId}/role")]
        public async Task<ActionResult> ChangeUserRole(Guid userId, [FromBody] ChangeUserRoleDto dto)
        {
            await _adminService.ChangeUserRoleAsync(userId, dto.Role);
            return Ok(new { message = "User role updated successfully" });
        }

        [HttpPatch("{userId}/toggle-active")]
        public async Task<ActionResult> ToggleUserActive(Guid userId)
        {
            await _adminService.ToggleUserActiveStatusAsync(userId);
            return Ok(new { message = "User status updated successfully" });
        }
    }
}
