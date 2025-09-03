using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.API.Models.User;

public record GetUserInfoResponse(int Id, string Name, string Email, string? Phone);
