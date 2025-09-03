namespace MovieBookingSystem.Domain.Models;

public record DurationSearch(int? Min, int? Max);

public record MovieSearchCriteria(string? Title, DurationSearch? DurationInMinutes,
    string? Language, string[]? Genres);