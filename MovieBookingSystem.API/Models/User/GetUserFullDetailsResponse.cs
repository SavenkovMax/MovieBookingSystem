namespace MovieBookingSystem.API.Models.User;

public record GetUserFullDetailsResponse(int Id, string Name, string Email,
    string? Phone, string[] Roles, int[] BookingIds);
