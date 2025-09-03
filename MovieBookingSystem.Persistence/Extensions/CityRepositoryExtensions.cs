using Microsoft.EntityFrameworkCore;
using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Interfaces.Repositories;
using MovieBookingSystem.Persistence.Repositories;

namespace MovieBookingSystem.Persistence.Extensions;

public static class CityRepositoryExtensions
{
    public static async Task<List<City>> GetCitiesWithCinemasAsync(this IRepository<City> cityRepository,
        CancellationToken cancellationToken)
    {
        var repository = (Repository<City>)cityRepository;

        return await repository._dbSet
            .AsNoTracking()
            .Include(x => x.Cinemas)
            .ToListAsync(cancellationToken);
    }

    public static async Task<List<Cinema>> GetCinemasAsync(this IRepository<City> cityRepository,
        int cityId, CancellationToken cancellationToken)
    {
        var repository = (Repository<City>)cityRepository;

        return await repository._dbSet
            .AsNoTracking()
            .Where(x => x.Id == cityId)
            .SelectMany(x => x.Cinemas)
            .Include(x => x.City)
            .ToListAsync(cancellationToken);
    }
}
