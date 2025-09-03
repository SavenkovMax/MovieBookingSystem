using Microsoft.EntityFrameworkCore;
using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Interfaces.Repositories;
using MovieBookingSystem.Persistence.Repositories;

namespace MovieBookingSystem.Persistence.Extensions;

public static class BookingRepositoryExtensions
{
    public static async Task ChangeStatusAsync(
        this IRepository<Booking> bookingRepository,
        int bookingId,
        BookingStatus status,
        CancellationToken cancellationToken)
    {
        var repository = (Repository<Booking>)bookingRepository;

        await repository._dbSet
            .Where(x => x.Id == bookingId)
            .ExecuteUpdateAsync(x => x
                .SetProperty(x => x.Status, status), cancellationToken);
    }
}
