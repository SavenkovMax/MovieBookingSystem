using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieBookingSystem.API.Models.Coupon;
using MovieBookingSystem.Domain.Interfaces.Services;

namespace MovieBookingSystem.API.Controllers;

[ApiController]
[Route("coupons")]
public class CouponsController(ICouponRegisterService couponRegisterService) : ControllerBase
{
    private readonly ICouponRegisterService _couponRegisterService = couponRegisterService;

    [HttpGet("{couponId:int}")]
    public async Task<IResult> GetCouponDetails(int couponId, CancellationToken cancellationToken)
    {
        var coupon = await _couponRegisterService.GetCouponDetailsAsync(couponId, cancellationToken);

        return Results.Ok(coupon);
    }

    [HttpGet]
    public async Task<IResult> GetCouponByCode(
        [FromQuery] string code,
        CancellationToken cancellationToken)
    {
        var coupon = await _couponRegisterService.GetCouponDetailsByCodeAsync(code, cancellationToken);

        return Results.Ok(coupon);
    }

    [Authorize(Policy = "CinemaManage")]
    [HttpGet("expired")]
    public async Task<IResult> GetExpiredCoupons(CancellationToken cancellationToken)
    {
        var coupons = await _couponRegisterService.GetExpiredCouponsAsync(cancellationToken);

        return Results.Ok(coupons);
    }

    [Authorize(Policy = "CinemaManage")]
    [HttpGet("not_expired")]
    public async Task<IResult> GetNotExpiredCoupons(CancellationToken cancellationToken)
    {
        var coupons = await _couponRegisterService.GetNotExpiredCouponsAsync(cancellationToken);

        return Results.Ok(coupons);
    }

    [Authorize(Policy = "CinemaManage")]
    [HttpPost]
    public async Task<IResult> RegisterCoupon(
        [FromBody] RegisterCouponRequest request,
        CancellationToken cancellationToken)
    {
        await _couponRegisterService.RegisterCouponAsync(request.Code, request.Discount,
            request.ExpirationDate, cancellationToken);

        return Results.Created();
    }

    [Authorize(Policy = "CinemaManage")]
    [HttpPatch("{couponId:int}")]
    public async Task<IResult> ExtendCoupon(
        int couponId,
        [FromBody] ExtendCouponRequest request,
        CancellationToken cancellationToken)
    {
        await _couponRegisterService.ExtendCouponAsync(couponId, request.ExpirationDate, cancellationToken);

        return Results.NoContent();
    }

    [Authorize(Policy = "CinemaManage")]
    [HttpDelete("{couponId:int}")]
    public async Task<IResult> DeleteCoupon(int couponId, CancellationToken cancellationToken)
    {
        await _couponRegisterService.DeleteAsync(couponId, cancellationToken);

        return Results.NoContent();
    }
}
