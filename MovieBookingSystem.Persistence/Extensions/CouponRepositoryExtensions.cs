using Microsoft.EntityFrameworkCore;
using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Interfaces.Repositories;
using MovieBookingSystem.Persistence.Repositories;
using System.Threading.Tasks;

namespace MovieBookingSystem.Persistence.Extensions;

public static class CouponRepositoryExtensions
{
    public static async Task<Coupon?> GetCouponByCodeAsync(this IRepository<Coupon> couponRepository,
        string code, CancellationToken cancellationToken)
    {
        var repository = (Repository<Coupon>)couponRepository;

        return await repository._dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code.Equals(code), cancellationToken);
    }

    public static async Task<List<Coupon>> GetExpiredCouponsAsync(this IRepository<Coupon> couponRepository,
        CancellationToken cancellationToken)
    {
        var repository = (Repository<Coupon>)couponRepository;

        return await repository._dbSet
            .AsNoTracking()
            .Where(x => x.ExpirationDate < DateTime.UtcNow)
            .ToListAsync(cancellationToken);
    }

    public static async Task<List<Coupon>> GetNotExpiredCouponsAsync(this IRepository<Coupon> couponRepository,
    CancellationToken cancellationToken)
    {
        var repository = (Repository<Coupon>)couponRepository;


        return await repository._dbSet
            .AsNoTracking()
            .Where(x => x.ExpirationDate > DateTime.UtcNow)
            .ToListAsync(cancellationToken);
    }

    public static async Task ExtendCouponAsync(
        this IRepository<Coupon> couponRepository,
        int couponId,
        DateTime expirationDate,
        CancellationToken cancellationToken)
    {
        var repository = (Repository<Coupon>)couponRepository;

        await repository._dbSet
            .Where(x => x.Id == couponId)
            .ExecuteUpdateAsync(x => x
                .SetProperty(x => x.ExpirationDate, expirationDate), cancellationToken);
    }
}
