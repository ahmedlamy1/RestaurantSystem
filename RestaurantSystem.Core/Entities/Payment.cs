namespace RestaurantSystem.Core.Entities
{
    public enum PaymentMethod
    {
        Cash,
        CreditCard,
        DebitCard,
        Online
    }

    public enum PaymentStatus
    {
        Pending,
        Completed,
        Failed
    }

    public class Payment : BaseEntity
    {
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod Method { get; set; } = PaymentMethod.Cash;
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public string TransactionId { get; set; } = string.Empty;
        public DateTime? PaidAt { get; set; }

        // Navigation Properties
        public Order Order { get; set; } = null!;
    }
}
