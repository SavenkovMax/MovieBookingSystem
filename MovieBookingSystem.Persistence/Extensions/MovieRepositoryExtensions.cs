using Microsoft.EntityFrameworkCore;
using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Interfaces.Repositories;
using MovieBookingSystem.Domain.Models.Sorting;
using MovieBookingSystem.Persistence.Repositories;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MovieBookingSystem.Persistence.Extensions;

public static class MovieRepositoryExtensions
{
    public static IQueryable<Movie> Sort(this IQueryable<Movie> query, SortParams sortParams)
    {
        if (sortParams.SortDirection == SortDirection.Descending)
        {
            return query.OrderByDescending(GetKeySelector(sortParams.OrderBy));
        }

        return query.OrderBy(GetKeySelector(sortParams.OrderBy));
    }

    private static Expression<Func<Movie, object>> GetKeySelector(string? orderBy)
    {
        if (string.IsNullOrEmpty(orderBy))
        {
            return x => x.Title;
        }

        return orderBy switch
        {
            nameof(Movie.DurationInMinutes) => x => x.DurationInMinutes,
            nameof(Movie.ReleaseDate) => x => x.ReleaseDate,
            _=> x => x.Title
        };
    }

    public static async Task<List<Movie>> SearchMoviesAsync(
        this IRepository<Movie> movieRepository,
        Expression<Func<Movie, bool>> filter,
        int page,
        int limit,
        SortParams sortParams,
        CancellationToken cancellationToken)
    {
        var repository = (Repository<Movie>)movieRepository;

        return await repository._dbSet
            .AsNoTracking()
            .Where(filter)
            .Sort(sortParams)
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

}
