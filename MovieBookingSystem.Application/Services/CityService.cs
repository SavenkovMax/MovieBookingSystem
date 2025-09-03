using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Exceptions;
using MovieBookingSystem.Domain.Interfaces;
using MovieBookingSystem.Domain.Interfaces.Services;
using MovieBookingSystem.Persistence.Extensions;

namespace MovieBookingSystem.Application.Services;

public class CityService : ICityService
{
    private readonly IUnitOfWork _unitOfWork;

    public CityService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task AddCityAsync(string cityName, CancellationToken cancellationToken)
    {
        var cityRepository = _unitOfWork.GetRepository<City>();
        var city = new City() { Name = cityName };
        await cityRepository.CreateAsync(city, cancellationToken);
    }

    public async Task<List<Cinema>> GetCinemasAsync(int cityId, CancellationToken cancellationToken)
    {
        var cityRepository = _unitOfWork.GetRepository<City>();

        return await cityRepository.GetCinemasAsync(cityId, cancellationToken);
    }

    public async Task<City> GetCityAsync(int cityId, CancellationToken cancellationToken)
    {
        var cityRepository = _unitOfWork.GetRepository<City>();
        var city = await cityRepository.GetByIdAsync(cityId, includeProperties: "Cinemas", cancellationToken: cancellationToken);
        if (city is null)
        {
            throw new EntityNotFoundException(nameof(City), cityId);
        }

        return city;
    }

    public async Task<List<City>> GetAllCitiesAsync(CancellationToken cancellationToken)
    {
        var cityRepository = _unitOfWork.GetRepository<City>();
        var cities = await cityRepository.GetCitiesWithCinemasAsync(cancellationToken);

        return cities;
    }

    public async Task DeleteAsync(int cityId, CancellationToken cancellationToken)
    {
        var cityRepository = _unitOfWork.GetRepository<City>();
        await cityRepository.DeleteAsync(cityId, cancellationToken);
    }
}
