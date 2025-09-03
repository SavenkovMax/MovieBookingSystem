using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.Domain.Interfaces.Services;

public interface IBookingService
{
    //Task<Booking> CreateBookingAsync(
    //    int userId,
    //    int showId,
    //    List<int> seatIds,
    //    CancellationToken cancellationToken = default);
    Task CancelBookingAsync(int bookingId, CancellationToken cancellationToken = default);
    Task<Booking> GetBookingDetailsAsync(int bookingId, CancellationToken cancellationToken = default);
}
