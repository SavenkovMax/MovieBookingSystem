using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Exceptions;
using MovieBookingSystem.Domain.Interfaces;
using MovieBookingSystem.Domain.Interfaces.Services;
using MovieBookingSystem.Persistence.Extensions;

namespace MovieBookingSystem.Application.Services;

public class CouponRegisterService(IUnitOfWork unitOfWork) : ICouponRegisterService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Coupon> GetCouponDetailsAsync(int couponId, CancellationToken cancellationToken)
    {
        var couponRepository = _unitOfWork.GetRepository<Coupon>();
        var coupon = await couponRepository.GetByIdAsync(couponId, cancellationToken: cancellationToken);
        if (coupon is null)
        {
            throw new EntityNotFoundException(nameof(Coupon), couponId);
        }

        return coupon;
    }

    public async Task<Coupon> GetCouponDetailsByCodeAsync(string code, CancellationToken cancellationToken)
    {
        var couponRepository = _unitOfWork.GetRepository<Coupon>();
        var coupon = await couponRepository.GetCouponByCodeAsync(code, cancellationToken);
        if (coupon is null)
        {
            throw new EntityNotFoundException(nameof(Coupon), code);
        }

        return coupon;
    }

    public async Task<List<Coupon>> GetNotExpiredCouponsAsync(CancellationToken cancellationToken)
    {
        var couponRepository = _unitOfWork.GetRepository<Coupon>();

        return await couponRepository.GetNotExpiredCouponsAsync(cancellationToken);
    }

    public async Task<List<Coupon>> GetExpiredCouponsAsync(CancellationToken cancellationToken)
    {
        var couponRepository = _unitOfWork.GetRepository<Coupon>();

        return await couponRepository.GetExpiredCouponsAsync(cancellationToken);
    }

    public async Task RegisterCouponAsync(
        string code,
        decimal discount,
        DateTime expirationDate,
        CancellationToken cancellationToken)
    {
        var couponRepository = _unitOfWork.GetRepository<Coupon>();
        var coupon = new Coupon() 
        {
            Code = code,
            Discount = discount,
            ExpirationDate = expirationDate 
        };

        await couponRepository.CreateAsync(coupon, cancellationToken);
    }

    public async Task ExtendCouponAsync(int couponId, DateTime expirationDate, CancellationToken cancellationToken)
    {
        var couponRepository = _unitOfWork.GetRepository<Coupon>();
        await couponRepository.ExtendCouponAsync(couponId, expirationDate, cancellationToken);
    }

    public async Task DeleteAsync(int couponId, CancellationToken cancellationToken)
    {
        var couponRepository = _unitOfWork.GetRepository<Coupon>();
        await couponRepository.DeleteAsync(couponId, cancellationToken);
    }
}
