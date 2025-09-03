namespace MovieBookingSystem.Domain.Entities;

public class User : EntityBase
{
    public required string Name { get; set; }
    public required string PasswordHash { get; set; }
    public required string Email { get; set; }
    public string? Phone {  get; set; }
    public List<Booking> Bookings { get; set; } = [];
    public List<Role> Roles { get; set; } = [];
}
