namespace RestaurantSystem.Core.Entities
{
    public class Review : BaseEntity
    {
        public int CustomerId { get; set; }
        public int MenuItemId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;

        // Navigation Properties
        public User Customer { get; set; } = null!;
        public MenuItem MenuItem { get; set; } = null!;
    }
}