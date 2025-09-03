using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using MovieBookingSystem.Application.Interfaces.Authentication;
using MovieBookingSystem.Infrastructure.Authentication;

namespace MovieBookingSystem.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services
            .AddScoped<IPasswordHasher, PasswordHasher>()
            .AddScoped<IJwtProvider, JwtProvider>();

        services
            .AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

        return services;
    }
}
