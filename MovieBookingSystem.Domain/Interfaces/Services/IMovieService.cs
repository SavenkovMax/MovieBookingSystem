using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Models;
using MovieBookingSystem.Domain.Models.Sorting;

namespace MovieBookingSystem.Domain.Interfaces.Services;

public interface IMovieService
{
    Task AddMovieAsync(
        string title,
        string description,
        int durationInMinutes,
        string language,
        DateOnly releaseDate,
        string[] genres,
        CancellationToken cancellationToken = default);
    Task<List<Movie>> SearchMoviesAsync(
        MovieSearchCriteria searchCriteria,
        int page,
        int limit,
        SortParams sortParams,
        CancellationToken cancellationToken = default);
    Task<Movie> GetMovieAsync(int movieId, CancellationToken cancellationToken = default);
    Task<List<Cinema>> GetCinemasShowingMovieAsync(int movieId, int cityId, CancellationToken cancellationToken = default);
    Task<List<Show>> GetShowsForMovieAndCinemaAsync(int movieId, int cinemaId, CancellationToken cancellationToken = default);
    Task DeleteAsync(int movieId, CancellationToken cancellationToken = default);
}
