using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.Domain.Interfaces.Services;

public interface ISeatAllocationService
{
    Task<List<Seat>> GetAvailableSeatsAsync(int showId, CancellationToken cancellationToken = default);
    Task<bool> ReserveSeatsAsync(int showId, List<int> seatIds, int userId, CancellationToken cancellationToken = default);
    Task ReleaseSeatsAsync(int showId, List<int> seatIds, CancellationToken cancellationToken = default);
}