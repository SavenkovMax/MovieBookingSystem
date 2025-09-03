using MovieBookingSystem.API.Models.Movie;
using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.API.Mapping;

public static class MovieMapping
{
    public static GetMovieResponse ToMovieResponse(this Movie movie)
    {
        var response = new GetMovieResponse(movie.Id, movie.Title, movie.Description, movie.DurationInMinutes,
            movie.Language, movie.ReleaseDate, movie.Genres, movie.Shows.Select(x => x.Id).ToArray());

        return response;
    }

    public static List<GetMovieResponse> ToMovieResponses(this ICollection<Movie> movies)
    {
        List<GetMovieResponse> responses = [];
        foreach (var movie in movies)
        {
            responses.Add(ToMovieResponse(movie));
        }

        return responses;
    }
}