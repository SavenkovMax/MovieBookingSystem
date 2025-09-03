namespace MovieBookingSystem.Domain.Entities;

public class Coupon : EntityBase
{
    public required string Code { get; set; }
    public decimal Discount { get; set; }
    public DateTime ExpirationDate { get; set; }
}
