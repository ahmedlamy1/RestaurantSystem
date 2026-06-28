namespace RestaurantSystem.Core.DTOs.MenuItem
{
    public class UpdateMenuItemDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Image { get; set; } = string.Empty;
        public int PreparationTime { get; set; }
        public int CategoryId { get; set; }
        public bool IsAvailable { get; set; }
    }
}