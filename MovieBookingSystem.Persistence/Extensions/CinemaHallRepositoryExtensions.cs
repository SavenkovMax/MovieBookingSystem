using Microsoft.EntityFrameworkCore;
using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Interfaces.Repositories;
using MovieBookingSystem.Persistence.Repositories;

namespace MovieBookingSystem.Persistence.Extensions;

public static class CinemaHallRepositoryExtensions
{
    public static async Task<CinemaHall?> GetWithCinemaAndShowsAsync(this IRepository<CinemaHall> hallRepository,
        int id, CancellationToken cancellationToken)
    {
        var repository = (Repository<CinemaHall>)hallRepository;

        return await repository.GetByIdAsync(
            id,
            includeProperties: "Cinema,Shows",
            tracking: false,
            cancellationToken);
    }

    public static async Task<List<CinemaHall>> GetByCinemaIdAsync(this IRepository<CinemaHall> hallRepository, 
        int cinemaId, CancellationToken cancellationToken)
    {
        var repository = (Repository<CinemaHall>)hallRepository;

        return await repository._dbSet
            .AsNoTracking()
            .Where(x => x.Cinema.Id == cinemaId)
            .Include(x => x.Cinema)
            .Include(x => x.Shows)
            .ToListAsync(cancellationToken);
    }
}
