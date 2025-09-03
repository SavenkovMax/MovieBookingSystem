namespace MovieBookingSystem.API.Models.Coupon;

public record RegisterCouponRequest(string Code, decimal Discount, DateTime ExpirationDate);
