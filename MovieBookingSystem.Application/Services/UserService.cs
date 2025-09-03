using Microsoft.Extensions.Caching.Memory;
using MovieBookingSystem.Application.Interfaces.Authentication;
using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Enums;
using MovieBookingSystem.Domain.Exceptions;
using MovieBookingSystem.Domain.Interfaces;
using MovieBookingSystem.Domain.Interfaces.Services;
using MovieBookingSystem.Persistence.Extensions;

namespace MovieBookingSystem.Application.Services;

public class UserService(
    IMemoryCache cache,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IJwtProvider jwtProvider) : IUserService
{
    private readonly IMemoryCache _cache = cache;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IPasswordHasher _passwordHasher = passwordHasher;
    private readonly IJwtProvider _jwtProvider = jwtProvider;

    public async Task RegisterAsync(
        string userName,
        string password,
        string email,
        CancellationToken cancellationToken)
    {
        var userRepository = _unitOfWork.GetRepository<User>();
        var roleRepository = _unitOfWork.GetRepository<Role>();
        var passwordHash = _passwordHasher.Generate(password);

        var role = await roleRepository.GetByIdAsync((int)RoleType.Admin, tracking: true,
            cancellationToken: cancellationToken);

        var user = new User()
        {
            Name = userName,
            PasswordHash = passwordHash,
            Email = email,
            Roles = [role]
        };

        await userRepository.CreateAsync(user, cancellationToken);
    }

    public async Task<string> LoginAsync(string email, string password, CancellationToken cancellationToken)
    {
        var userRepository = _unitOfWork.GetRepository<User>();
        var user = await userRepository.GetByEmailAsync(email, false, cancellationToken);
        if (user is null)
        {
            throw new FailedToLoginException("You have entered an invalid username or password");
        }

        var result = _passwordHasher.Verify(password, user.PasswordHash);
        if (!result)
        {
            throw new FailedToLoginException("You have entered an invalid username or password");
        }

        var token = _jwtProvider.GenerateToken(user);
        return token;
    }

    public async Task<User> GetAccountInfoAsync(int userId, CancellationToken cancellationToken)
    {
        var userRepository = _unitOfWork.GetRepository<User>();
        var user = await userRepository.GetByIdAsync(userId, cancellationToken: cancellationToken);
        if (user is null)
        {
            throw new EntityNotFoundException(nameof(User), userId);
        }

        return user;
    }

    public async Task<User> GetAccountFullInfoAsync(int userId, CancellationToken cancellationToken)
    {
        var userRepository = _unitOfWork.GetRepository<User>();
        var user = await userRepository.GetByIdAsync(userId, includeProperties: "Roles,Bookings",
            cancellationToken: cancellationToken);

        if (user is null)
        {
            throw new EntityNotFoundException(nameof(User), userId);
        }

        return user;
    }

    public async Task AddPhoneAsync(int userId, string phone, CancellationToken cancellationToken)
    {
        var userRepository = _unitOfWork.GetRepository<User>();
        await userRepository.AddPhoneAsync(userId, phone, cancellationToken);
    }

    public async Task DeleteAsync(int userId, CancellationToken cancellationToken)
    {
        var userRepository = _unitOfWork.GetRepository<User>();
        await userRepository.DeleteAsync(userId, cancellationToken);
    }

    public async Task<HashSet<PermissionType>> GetPermissionsAsync(int userId, CancellationToken cancellationToken)
    {
        if (_cache.TryGetValue<HashSet<PermissionType>>($"UserRole_{userId}", out var permissions) 
            && permissions is not null)
        {
            return permissions;
        }

        var userRepository = _unitOfWork.GetRepository<User>();
        var permissionsFromDb = await userRepository.GetUserPermissionsAsync(userId, cancellationToken);
        _cache.Set($"UserRole_{userId}", permissionsFromDb, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
        });

        return permissionsFromDb;
    }
}
