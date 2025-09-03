using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieBookingSystem.API.Mapping;
using MovieBookingSystem.API.Models.Movie;
using MovieBookingSystem.API.Models.Pagination;
using MovieBookingSystem.Domain.Interfaces.Services;
using MovieBookingSystem.Domain.Models;
using MovieBookingSystem.Domain.Models.Sorting;

namespace MovieBookingSystem.API.Controllers;

[ApiController]
[Route("movies")]
public class MoviesController(IMovieService movieService) : ControllerBase
{
    private readonly IMovieService _movieService = movieService;

    [HttpGet]
    public async Task<IResult> GetBySearchCriteria(
        [FromQuery] string? title,
        [FromQuery] DurationSearch? durationSearch,
        [FromQuery] string? language,
        [FromQuery] string[]? genres,
        [FromQuery] Pagination pagination,
        [FromQuery] SortParams sortParams,
        CancellationToken cancellationToken)
    {
        var searchCriteria = new MovieSearchCriteria(title, durationSearch, language, genres);
        var movies = await _movieService.SearchMoviesAsync(searchCriteria, pagination.Page,
            pagination.Limit, sortParams, cancellationToken);

        return Results.Ok(movies.ToMovieResponses());
    }

    [HttpGet("{movieId:int}")]
    public async Task<IResult> GetMovie(int movieId, CancellationToken cancellationToken)
    {
        var movie = await _movieService.GetMovieAsync(movieId, cancellationToken);
        return Results.Ok(movie.ToMovieResponse());
    }

    [HttpGet("{movieId:int}/city/{cityId:int}")]
    public async Task<IResult> GetCinemasShowingMovie(
        int movieId,
        int cityId,
        CancellationToken cancellationToken)
    {
        var cinemas = await _movieService.GetCinemasShowingMovieAsync(movieId, cityId, cancellationToken);

        return Results.Ok(cinemas.ToCinemaResponses());
    }

    [HttpGet("{movieId:int}/cinema/{cinemaId:int}")]
    public async Task<IResult> GetShowsForMovieAndCinema(
        int movieId,
        int cinemaId,
        CancellationToken cancellationToken)
    {
        var shows = await _movieService.GetShowsForMovieAndCinemaAsync(movieId, cinemaId, cancellationToken);

        return Results.Ok(shows.ToShowDetailsResponses());
    }

    [Authorize(Policy = "MovieCreate")]
    [HttpPost]
    public async Task<IResult> AddMovie(
        [FromBody] AddMovieRequest request,
        CancellationToken cancellationToken)
    {
        await _movieService.AddMovieAsync(request.Title, request.Description, request.DurationInMinutes, request.Language,
            request.ReleaseDate, request.Genres, cancellationToken);

        return Results.Created();
    }

    [Authorize(Policy = "MovieCreate")]
    [HttpDelete("{movieId:int}")]
    public async Task<IResult> DeleteMovie(int movieId, CancellationToken cancellationToken)
    {
        await _movieService.DeleteAsync(movieId, cancellationToken);
        return Results.NoContent();
    }
}
