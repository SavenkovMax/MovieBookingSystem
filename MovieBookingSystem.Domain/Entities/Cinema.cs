namespace MovieBookingSystem.Domain.Entities;

public class Cinema : EntityBase
{
    public required string Name { get; set; }
    public required City City { get; set; }
    public List<CinemaHall> Halls { get; set; } = [];
}
