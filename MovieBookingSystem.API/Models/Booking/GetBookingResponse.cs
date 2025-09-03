namespace MovieBookingSystem.API.Models.Booking;

public record GetBookingResponse(int Id, int NumberOfSeats, DateTime Timestamp,
    string BookingStatus, int ShowId, int UserId, int[] SeatIds, int PaymentId);

