using RestaurantSystem.Core.Entities;

namespace RestaurantSystem.Core.DTOs.Order
{
    public class UpdateOrderStatusDto
    {
        public OrderStatus Status { get; set; }
    }
}