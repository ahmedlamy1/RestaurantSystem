namespace RestaurantSystem.Core.DTOs
{
    public class TopMenuItemDto
    {
        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; } = string.Empty;
        public int TotalOrdered { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}