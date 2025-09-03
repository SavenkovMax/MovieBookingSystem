using MovieBookingSystem.Application.Filtering;
using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Interfaces;
using MovieBookingSystem.Domain.Exceptions;
using MovieBookingSystem.Domain.Interfaces.Services;
using MovieBookingSystem.Domain.Models;
using MovieBookingSystem.Persistence.Extensions;
using MovieBookingSystem.Domain.Models.Sorting;

namespace MovieBookingSystem.Application.Services;

public class MovieService : IMovieService
{
    private readonly IUnitOfWork _unitOfWork;

    public MovieService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task AddMovieAsync(
        string title,
        string description,
        int durationInMinutes,
        string language,
        DateOnly releaseDate,
        string[] genres,
        CancellationToken cancellationToken)
    {
        var movieRepository = _unitOfWork.GetRepository<Movie>();

        var movie = new Movie()
        {
            Title = title,
            Description = description,
            DurationInMinutes = durationInMinutes,
            Language = language,
            ReleaseDate = releaseDate,
            Genres = genres
        };

        await movieRepository.CreateAsync(movie, cancellationToken);
    }

    public async Task<List<Movie>> SearchMoviesAsync(
        MovieSearchCriteria searchCriteria,
        int page,
        int limit,
        SortParams sortParams,
        CancellationToken cancellationToken)
    {
        var filter = MovieFilterBuilder.BuildFilterExpression(searchCriteria);
        var repository = _unitOfWork.GetRepository<Movie>();

        return await repository.SearchMoviesAsync(filter, page, limit, sortParams, cancellationToken);
    }

    public async Task<Movie> GetMovieAsync(int movieId, CancellationToken cancellationToken)
    {
        var repository = _unitOfWork.GetRepository<Movie>();
        var movie =  await repository.GetByIdAsync(movieId, "Shows", false, cancellationToken);
        if (movie is null)
        {
            throw new EntityNotFoundException(nameof(Movie), movieId);
        }

        return movie;
    }

    public async Task<List<Cinema>> GetCinemasShowingMovieAsync(
        int movieId,
        int cityId,
        CancellationToken cancellationToken)
    {
        var cinemaRepository = _unitOfWork.GetRepository<Cinema>();
        var cinemas = await cinemaRepository.GetCinemasShowingMovieAsync(movieId, cityId, cancellationToken);

        return cinemas;
    }

    public async Task<List<Show>> GetShowsForMovieAndCinemaAsync(
        int movieId,
        int cinemaId,
        CancellationToken cancellationToken)
    {
        var cinemaRepository = _unitOfWork.GetRepository<Cinema>();
        var shows = await cinemaRepository.GetShowsForMovieAndCinemaAsync(movieId, cinemaId, cancellationToken);

        return shows;
    }

    public async Task DeleteAsync(int movieId, CancellationToken cancellationToken)
    {
        var repository = _unitOfWork.GetRepository<Movie>();
        await repository.DeleteAsync(movieId, cancellationToken);
    }
}
