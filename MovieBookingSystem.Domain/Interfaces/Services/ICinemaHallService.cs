using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.Domain.Interfaces.Services;

public interface ICinemaHallService
{
    Task<CinemaHall> GetHallAsync(int hallId, CancellationToken cancellationToken = default);
    Task AddHallToCinemaAsync(int cinemaId, string name, int totalSeats, CancellationToken cancellationToken = default);
    Task<List<CinemaHall>> GetHallsByCinemaIdAsync(int cinemaId, CancellationToken cancellationToken = default);
    Task DeleteAsync(int hallId, CancellationToken cancellationToken= default);
}
