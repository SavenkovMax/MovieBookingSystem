namespace MovieBookingSystem.Domain.Entities;

public class CinemaHall : EntityBase
{
    public required string Name { get; set; }
    public int TotalSeats { get; set; }
    public required Cinema Cinema { get; set; }
    public List<Show> Shows { get; set; } = [];
}
