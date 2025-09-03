namespace MovieBookingSystem.API.Models.City;

public record GetCityResponse(int Id, string Name, int[] CinemaIds);