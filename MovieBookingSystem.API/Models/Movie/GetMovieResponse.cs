namespace MovieBookingSystem.API.Models.Movie;

public record GetMovieResponse(int Id, string Title, string Description,
    int DurationInMinutes, string Language, DateOnly ReleaseDate, string[] Genres, int[] ShowIds);
