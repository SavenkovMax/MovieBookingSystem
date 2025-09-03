using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.Domain.Interfaces.Services;

public interface ICouponRegisterService
{
    Task RegisterCouponAsync(
        string code,
        decimal discount,
        DateTime expirationDate,
        CancellationToken cancellationToken = default);
    Task<Coupon> GetCouponDetailsAsync(int couponId, CancellationToken cancellationToken = default);
    Task<Coupon> GetCouponDetailsByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<List<Coupon>> GetNotExpiredCouponsAsync(CancellationToken cancellationToken = default);
    Task<List<Coupon>> GetExpiredCouponsAsync(CancellationToken cancellationToken = default);
    Task ExtendCouponAsync(int couponId, DateTime expirationDate, CancellationToken cancellationToken = default);
    Task DeleteAsync(int couponId, CancellationToken cancellationToken = default);
}
