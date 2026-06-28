using RestaurantSystem.Core.DTOs.Order;

namespace RestaurantSystem.Core.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetAllAsync();
        Task<OrderDto?> GetByIdAsync(int id);
        Task<IEnumerable<OrderDto>> GetMyOrdersAsync(int customerId);
        Task<OrderDto> CreateAsync(int customerId, CreateOrderDto createOrderDto);
        Task<OrderDto> UpdateStatusAsync(int id, UpdateOrderStatusDto updateOrderStatusDto);
        Task CancelAsync(int id, int customerId);
    }
}