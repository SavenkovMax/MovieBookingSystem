namespace MovieBookingSystem.Domain.Entities;

public class Movie : EntityBase
{
    public required string Title { get; set; }
    public string Description { get; set; } = string.Empty;
    public int DurationInMinutes { get; set; }
    public required string Language {  get; set; }
    public DateOnly ReleaseDate { get; set; }
    public required string[] Genres { get; set; }
    public List<Show> Shows { get; set; } = [];
}
