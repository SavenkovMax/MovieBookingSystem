using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.Domain.Interfaces.Services;

public interface ICityService
{
    Task AddCityAsync(string cityName, CancellationToken cancellationToken = default);
    Task<List<Cinema>> GetCinemasAsync(int cityId, CancellationToken cancellationToken = default);
    Task<City> GetCityAsync(int cityId, CancellationToken cancellationToken = default);
    Task<List<City>> GetAllCitiesAsync(CancellationToken cancellationToken = default);
    Task DeleteAsync(int cityId, CancellationToken cancellationToken = default);
}
