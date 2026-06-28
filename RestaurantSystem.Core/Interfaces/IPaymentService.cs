using RestaurantSystem.Core.DTOs.Payment;

namespace RestaurantSystem.Core.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentDto> CreateAsync(CreatePaymentDto createPaymentDto);
        Task<PaymentDto?> GetByOrderIdAsync(int orderId);
        Task<IEnumerable<PaymentDto>> GetAllAsync();
    }
}