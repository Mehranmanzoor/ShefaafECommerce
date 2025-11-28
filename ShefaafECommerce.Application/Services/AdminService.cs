using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ShefaafECommerce.Application.DTOs.Admin;
using ShefaafECommerce.Application.Interfaces;
using ShefaafECommerce.Domain.Enums;
using ShefaafECommerce.Infrastructure.Data;

namespace ShefaafECommerce.Application.Services
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public AdminService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<AdminSummaryDto> GetDashboardSummaryAsync()
        {
            var now = DateTime.UtcNow;
            var startOfMonth = new DateTime(now.Year, now.Month, 1);

            var totalRevenue = await _context.Orders
                .Where(o => o.Status != OrderStatus.Cancelled && o.Status != OrderStatus.Refunded)
                .SumAsync(o => o.Total);

            var totalOrders = await _context.Orders.CountAsync();
            var totalCustomers = await _context.Users.Where(u => u.Role == UserRole.Customer).CountAsync();
            var pendingOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Pending);

            var monthlyRevenue = await _context.Orders
                .Where(o => o.CreatedAt >= startOfMonth && 
                           o.Status != OrderStatus.Cancelled && 
                           o.Status != OrderStatus.Refunded)
                .SumAsync(o => o.Total);

            var monthlyOrders = await _context.Orders
                .Where(o => o.CreatedAt >= startOfMonth)
                .CountAsync();

            return new AdminSummaryDto
            {
                TotalRevenue = totalRevenue,
                TotalOrders = totalOrders,
                TotalCustomers = totalCustomers,
                PendingOrders = pendingOrders,
                MonthlyRevenue = monthlyRevenue,
                MonthlyOrders = monthlyOrders
            };
        }

        public async Task<List<TopProductDto>> GetTopProductsAsync(int count = 10)
        {
            var topProducts = await _context.OrderItems
                .Include(oi => oi.Product)
                .ThenInclude(p => p.Images)
                .GroupBy(oi => new { oi.ProductId, oi.ProductName })
                .Select(g => new TopProductDto
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.ProductName,
                    ProductImage = g.FirstOrDefault().Product.Images
                        .FirstOrDefault(i => i.IsPrimary).ImageUrl,
                    TotalSold = g.Sum(oi => oi.Quantity),
                    TotalRevenue = g.Sum(oi => oi.Total)
                })
                .OrderByDescending(p => p.TotalRevenue)
                .Take(count)
                .ToListAsync();

            return topProducts;
        }

        public async Task<List<MonthlySalesDto>> GetMonthlySalesAsync(int months = 12)
        {
            var startDate = DateTime.UtcNow.AddMonths(-months);

            var monthlySales = await _context.Orders
                .Where(o => o.CreatedAt >= startDate && 
                           o.Status != OrderStatus.Cancelled && 
                           o.Status != OrderStatus.Refunded)
                .GroupBy(o => new { o.CreatedAt.Year, o.CreatedAt.Month })
                .Select(g => new MonthlySalesDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    MonthName = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(g.Key.Month),
                    Revenue = g.Sum(o => o.Total),
                    OrderCount = g.Count()
                })
                .OrderBy(m => m.Year)
                .ThenBy(m => m.Month)
                .ToListAsync();

            return monthlySales;
        }

        public async Task<PaginatedResponseDto<UserResponseDto>> GetAllUsersAsync(int page, int pageSize, string search = null)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(u => u.Email.Contains(search) || 
                                        u.FirstName.Contains(search) || 
                                        u.LastName.Contains(search));
            }

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var users = await query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var userDtos = new List<UserResponseDto>();

            foreach (var user in users)
            {
                var totalOrders = await _context.Orders.CountAsync(o => o.UserId == user.Id);
                var totalSpent = await _context.Orders
                    .Where(o => o.UserId == user.Id && 
                               o.Status != OrderStatus.Cancelled && 
                               o.Status != OrderStatus.Refunded)
                    .SumAsync(o => (decimal?)o.Total) ?? 0;

                userDtos.Add(new UserResponseDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Role = user.Role,
                    IsActive = user.IsActive,
                    TotalOrders = totalOrders,
                    TotalSpent = totalSpent,
                    CreatedAt = user.CreatedAt
                });
            }

            return new PaginatedResponseDto<UserResponseDto>
            {
                Data = userDtos,
                Page = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                HasNextPage = page < totalPages,
                HasPreviousPage = page > 1
            };
        }

        public async Task<bool> ChangeUserRoleAsync(Guid userId, UserRole role)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return false;

            user.Role = role;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ToggleUserActiveStatusAsync(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return false;

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
