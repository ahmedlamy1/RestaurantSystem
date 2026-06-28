namespace RestaurantSystem.Core.DTOs
{
    public class DashboardDto
    {
        public int TotalOrders { get; set; }
        public int TotalUsers { get; set; }
        public int TotalMenuItems { get; set; }
        public int TotalCategories { get; set; }
        public decimal TotalRevenue { get; set; }
        public int PendingOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public List<TopMenuItemDto> TopMenuItems { get; set; } = new List<TopMenuItemDto>();
        public List<RecentOrderDto> RecentOrders { get; set; } = new List<RecentOrderDto>();
    }
}