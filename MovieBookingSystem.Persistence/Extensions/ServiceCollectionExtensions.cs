using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MovieBookingSystem.Domain.Interfaces;

namespace MovieBookingSystem.Persistence.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddDbContext<MovieBookingDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString(nameof(MovieBookingDbContext)));
        });

        return services;
    }
}
