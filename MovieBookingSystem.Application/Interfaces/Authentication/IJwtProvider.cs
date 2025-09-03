using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.Application.Interfaces.Authentication;

public interface IJwtProvider
{
    string GenerateToken(User user);
}
