namespace MovieBookingSystem.Domain.Entities;

public class Booking : EntityBase
{
    public int NumberOfSeats { get; set; }
    public DateTime TimeStamp { get; set; }
    public BookingStatus Status { get; set; }
    public required Show Show { get; set; }
    public required User User { get; set; }
    public List<Seat> Seats { get; set; } = [];
    public required Payment Payment { get; set; }
}

public enum BookingStatus
{
    Pending,
    Confirmed,
    Cancelled
}