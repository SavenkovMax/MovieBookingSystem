namespace MovieBookingSystem.API.Models.Show;

public record ScheduleShowRequest(DateTime StartTime, DateTime EndTime, int HallId, int MovieId);
