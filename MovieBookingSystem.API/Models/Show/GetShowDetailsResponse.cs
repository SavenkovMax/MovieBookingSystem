namespace MovieBookingSystem.API.Models.Show;

public record GetShowDetailsResponse(int Id, DateTime StartTime, DateTime EndTime,
    int HallId, int MovieId, int[] SeatIds);
