using Microsoft.Extensions.DependencyInjection;
using MovieBookingSystem.Application.Services;
using MovieBookingSystem.Domain.Interfaces.Services;

namespace MovieBookingSystem.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services
            .AddScoped<IBookingService, BookingService>()
            .AddScoped<ICinemaService, CinemaService>()
            .AddScoped<ICityService, CityService>()
            .AddScoped<ICinemaHallService, CinemaHallService>()
            .AddScoped<ICouponRegisterService, CouponRegisterService>()
            .AddScoped<IMovieService, MovieService>()
            .AddScoped<ISeatAllocationService, SeatAllocationService>()
            .AddScoped<IShowScheduleService, ShowScheduleService>()
            .AddScoped<IUserService, UserService>();

        return services;
    }
}
