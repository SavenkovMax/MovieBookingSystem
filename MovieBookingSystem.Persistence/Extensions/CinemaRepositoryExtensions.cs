using Microsoft.EntityFrameworkCore;
using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Interfaces.Repositories;
using MovieBookingSystem.Persistence.Repositories;

namespace MovieBookingSystem.Persistence.Extensions;

public static class CinemaRepositoryExtensions
{
    public static async Task<List<Cinema>> GetByCityIdAsync(this IRepository<Cinema> cinemaRepository,
        int cityId, CancellationToken cancellationToken)
    {
        var repository = (Repository<Cinema>)cinemaRepository;

        return await repository._dbSet
            .AsNoTracking()
            .Where(x => x.City.Id == cityId)
            .Include(x => x.City)
            .Include(x => x.Halls)
            .ToListAsync(cancellationToken);
    }

    public static async Task<Cinema?> GetWithDetailsAsync(this IRepository<Cinema> cinemaRepository,
        int cinemaId, CancellationToken cancellationToken)
    {
        var repository = (Repository<Cinema>)cinemaRepository;

        return await repository.GetByIdAsync(cinemaId, "City,Halls", false, cancellationToken);
    }

    public static async Task<List<Show>> GetShowsForMovieAndCinemaAsync(
        this IRepository<Cinema> cinemaRepository,
        int movieId,
        int cinemaId,
        CancellationToken cancellationToken)
    {
        var repository = (Repository<Cinema>)cinemaRepository;

        return await repository._dbSet
            .AsNoTracking()
            .Where(x => x.Id == cinemaId)
            .SelectMany(x => x.Halls)
            .SelectMany(x => x.Shows)
            .Where(x => x.Id == movieId)
            .ToListAsync(cancellationToken);
    }

    public static async Task<List<Cinema>> GetCinemasShowingMovieAsync(
        this IRepository<Cinema> cinemaRepository,
        int movieId,
        int cityId,
        CancellationToken cancellationToken)
    {
        var repository = (Repository<Cinema>)cinemaRepository;

        return await repository._dbSet
            .AsNoTracking()
            .Where(x => x.City.Id == cityId)
            .Where(x => x.Halls
                .Any(x => x.Shows
                    .Any(x => x.Movie.Id == movieId)))
            .Include(x => x.City)
            .ToListAsync (cancellationToken);
    }

    public static async Task RenameCinemaAsync(
        this IRepository<Cinema> cinemaRepository,
        int cinemaId,
        string name,
        CancellationToken cancellationToken)
    {
        var repository = (Repository<Cinema>)cinemaRepository;

        await repository._dbSet
            .Where(x => x.Id == cinemaId)
            .ExecuteUpdateAsync(x => x
                .SetProperty(x => x.Name, name), cancellationToken);
    }
}
