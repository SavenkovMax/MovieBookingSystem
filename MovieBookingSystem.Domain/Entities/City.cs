namespace MovieBookingSystem.Domain.Entities;

public class City : EntityBase
{
    public required string Name { get; set; }
    public List<Cinema> Cinemas { get; set; } = [];
}