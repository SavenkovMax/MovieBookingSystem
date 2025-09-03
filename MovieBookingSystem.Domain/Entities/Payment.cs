namespace MovieBookingSystem.Domain.Entities;

public class Payment : EntityBase
{
    public decimal Amount { get; set; }
    public DateTime TimeStamp { get; set; }
    public PaymentStatus Status { get; set; }
    public PaymentMethod Method { get; set; }
    public required Booking Booking { get; set; }
    public Coupon? AppliedCoupon { get; set; }
}

public enum PaymentStatus
{
    Pending,
    Completed,
    Failed,
    Refunded
}

public enum PaymentMethod
{
    CreditCard,
    Cash
}