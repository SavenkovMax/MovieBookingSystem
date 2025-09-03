using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.API.Models.Movie;

public record AddMovieRequest(string Title, string Description, int DurationInMinutes,
    string Language, DateOnly ReleaseDate, string[] Genres);