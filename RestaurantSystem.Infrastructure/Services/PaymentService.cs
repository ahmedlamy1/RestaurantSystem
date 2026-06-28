using RestaurantSystem.Core.DTOs.Payment;
using RestaurantSystem.Core.Entities;
using RestaurantSystem.Core.Interfaces;

namespace RestaurantSystem.Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PaymentDto> CreateAsync(CreatePaymentDto createPaymentDto)
        {
            // التحقق من الأوردر
            var order = await _unitOfWork.Orders.GetByIdAsync(createPaymentDto.OrderId);
            if (order == null)
                throw new Exception("Order not found");

            // التحقق إن الأوردر مش متدفعش قبل كده
            var payments = await _unitOfWork.Payments.GetAllAsync();
            var existingPayment = payments.FirstOrDefault(p => p.OrderId == createPaymentDto.OrderId);
            if (existingPayment != null)
                throw new Exception("Order already paid");

            var payment = new Payment
            {
                OrderId = createPaymentDto.OrderId,
                Amount = order.TotalPrice,
                Method = createPaymentDto.Method,
                Status = PaymentStatus.Completed,
                TransactionId = Guid.NewGuid().ToString(),
                PaidAt = DateTime.UtcNow
            };

            await _unitOfWork.Payments.AddAsync(payment);
            await _unitOfWork.SaveChangesAsync();

            return new PaymentDto
            {
                Id = payment.Id,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                Method = payment.Method,
                Status = payment.Status,
                TransactionId = payment.TransactionId,
                PaidAt = payment.PaidAt,
                CreatedAt = payment.CreatedAt
            };
        }

        public async Task<PaymentDto?> GetByOrderIdAsync(int orderId)
        {
            var payments = await _unitOfWork.Payments.GetAllAsync();
            var payment = payments.FirstOrDefault(p => p.OrderId == orderId);
            if (payment == null) return null;

            return new PaymentDto
            {
                Id = payment.Id,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                Method = payment.Method,
                Status = payment.Status,
                TransactionId = payment.TransactionId,
                PaidAt = payment.PaidAt,
                CreatedAt = payment.CreatedAt
            };
        }

        public async Task<IEnumerable<PaymentDto>> GetAllAsync()
        {
            var payments = await _unitOfWork.Payments.GetAllAsync();

            return payments.Select(p => new PaymentDto
            {
                Id = p.Id,
                OrderId = p.OrderId,
                Amount = p.Amount,
                Method = p.Method,
                Status = p.Status,
                TransactionId = p.TransactionId,
                PaidAt = p.PaidAt,
                CreatedAt = p.CreatedAt
            });
        }
    }
}