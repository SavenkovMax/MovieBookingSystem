using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.Domain.Interfaces.Services;

public interface ICinemaService
{
    Task AddCinemaToCityAsync(int cityId, string cinemaName, CancellationToken cancellationToken = default);
    Task<Cinema> GetCinemaAsync(int cinemaId, CancellationToken cancellationToken = default);
    Task RenameAsync(int cinemaId, string cinemaName, CancellationToken cancellationToken = default);
    Task DeleteAsync(int cinemaId, CancellationToken cancellationToken = default);
}
