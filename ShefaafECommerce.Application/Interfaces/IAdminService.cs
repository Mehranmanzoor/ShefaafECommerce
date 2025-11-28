using ShefaafECommerce.Application.DTOs.Admin;
using ShefaafECommerce.Domain.Enums;

namespace ShefaafECommerce.Application.Interfaces
{
    public interface IAdminService
    {
        Task<AdminSummaryDto> GetDashboardSummaryAsync();
        Task<List<TopProductDto>> GetTopProductsAsync(int count = 10);
        Task<List<MonthlySalesDto>> GetMonthlySalesAsync(int months = 12);
        Task<PaginatedResponseDto<UserResponseDto>> GetAllUsersAsync(int page, int pageSize, string search = null);
        Task<bool> ChangeUserRoleAsync(Guid userId, UserRole role);
        Task<bool> ToggleUserActiveStatusAsync(Guid userId);
    }
}
 