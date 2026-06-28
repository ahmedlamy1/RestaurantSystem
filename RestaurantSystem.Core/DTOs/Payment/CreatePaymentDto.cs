using RestaurantSystem.Core.Entities;

namespace RestaurantSystem.Core.DTOs.Payment
{
    public class CreatePaymentDto
    {
        public int OrderId { get; set; }
        public PaymentMethod Method { get; set; }
    }
}