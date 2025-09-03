namespace MovieBookingSystem.API.Models.CinemaHall;

public record AddCinemaHallRequest(string Name, int TotalSeats, int CinemaId);
