namespace RestaurantSystem.Core.DTOs.Review
{
    public class CreateReviewDto
    {
        public int MenuItemId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
    }
}