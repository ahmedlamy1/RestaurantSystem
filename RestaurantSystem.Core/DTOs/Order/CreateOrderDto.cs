namespace RestaurantSystem.Core.DTOs.Order
{
    public class CreateOrderDto
    {
        public string Notes { get; set; } = string.Empty;
        public List<CreateOrderItemDto> OrderItems { get; set; } = new List<CreateOrderItemDto>();
    }
}