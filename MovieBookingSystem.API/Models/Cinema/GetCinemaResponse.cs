namespace MovieBookingSystem.API.Models.Cinema;

public record GetCinemaResponse(int Id, string Name, int CityId, int[] HallIds);
