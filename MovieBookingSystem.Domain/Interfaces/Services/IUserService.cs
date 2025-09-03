using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Enums;

namespace MovieBookingSystem.Domain.Interfaces.Services;

public interface IUserService
{
    Task RegisterAsync(string userName, string password, string email, CancellationToken cancellationToken = default);
    Task<string> LoginAsync(string email, string password, CancellationToken cancellationToken = default);
    Task AddPhoneAsync(int userId, string phone, CancellationToken cancellationToken= default);
    Task<User> GetAccountInfoAsync(int userId, CancellationToken cancellationToken = default);
    Task<User> GetAccountFullInfoAsync(int userId, CancellationToken cancellationToken = default);
    Task DeleteAsync(int userId, CancellationToken cancellationToken = default);
    Task<HashSet<PermissionType>> GetPermissionsAsync(int userId, CancellationToken cancellationToken = default);
}
