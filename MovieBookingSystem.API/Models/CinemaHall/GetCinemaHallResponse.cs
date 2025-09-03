namespace MovieBookingSystem.API.Models.CinemaHall;

public record GetCinemaHallResponse(int Id, string Name, int TotalSeats, int CinemaId, int[] ShowIds);
