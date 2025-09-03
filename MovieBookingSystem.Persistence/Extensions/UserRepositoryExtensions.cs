using Microsoft.EntityFrameworkCore;
using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Enums;
using MovieBookingSystem.Domain.Interfaces.Repositories;
using MovieBookingSystem.Persistence.Repositories;

namespace MovieBookingSystem.Persistence.Extensions;

public static class UserRepositoryExtensions
{
    public static async Task<User?> GetByEmailAsync(this IRepository<User> userRepository,
        string email, bool tracking, CancellationToken cancellationToken)
    {
        var repository = (Repository<User>)userRepository;
        IQueryable<User> query = repository._dbSet;

        if (!tracking)
        {
            query = query.AsNoTracking();
        }

        return await query.FirstOrDefaultAsync(x => x.Email.Equals(email), cancellationToken);
    }

    public static async Task<HashSet<PermissionType>> GetUserPermissionsAsync(
        this IRepository<User> userRepository,
        int userId,
        CancellationToken cancellationToken)
    {
        var repository = (Repository<User>)userRepository;

        var roles = await repository._dbSet
            .AsNoTracking()
            .Include(x => x.Roles)
            .ThenInclude(x => x.Permissions)
            .Where(x => x.Id == userId)
            .Select(x => x.Roles)
            .ToListAsync(cancellationToken);

        return roles
            .SelectMany(x => x)
            .SelectMany(x => x.Permissions)
            .Select(x => (PermissionType)x.Id)
            .ToHashSet();
    }

    public static async Task AddPhoneAsync(
        this IRepository<User> userRepository,
        int userId,
        string phone,
        CancellationToken cancellationToken)
    {
        var repository = (Repository<User>)userRepository;

        await repository._dbSet
            .Where(x => x.Id == userId)
            .ExecuteUpdateAsync(x => x
                .SetProperty(x => x.Phone, phone), cancellationToken);
    }
}
