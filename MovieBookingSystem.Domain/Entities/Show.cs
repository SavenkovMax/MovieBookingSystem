namespace MovieBookingSystem.Domain.Entities;

public class Show : EntityBase
{
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public required CinemaHall CinemaHall { get; set; }
    public required Movie Movie { get; set; }
    public List<Seat> Seats { get; set; } = [];
}
