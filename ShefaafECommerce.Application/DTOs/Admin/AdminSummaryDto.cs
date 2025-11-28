using ShefaafECommerce.Domain.Enums;

namespace ShefaafECommerce.Application.DTOs.Admin
{
    public class AdminSummaryDto
    {
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int TotalCustomers { get; set; }
        public int PendingOrders { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public int MonthlyOrders { get; set; }
    }

   
}

  



