using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Exceptions;
using MovieBookingSystem.Domain.Interfaces;
using MovieBookingSystem.Domain.Interfaces.Services;
using MovieBookingSystem.Persistence.Extensions;

namespace MovieBookingSystem.Application.Services;

public class CinemaService : ICinemaService
{
    private readonly IUnitOfWork _unitOfWork;

    public CinemaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task AddCinemaToCityAsync(int cityId, string cinemaName, CancellationToken cancellationToken)
    {
        var cinemaRepository = _unitOfWork.GetRepository<Cinema>();
        var cityRepository = _unitOfWork.GetRepository<City>();

        var city = await cityRepository.GetByIdAsync(cityId, null, tracking : true, cancellationToken);

        if (city is null)
        {
            throw new EntityNotFoundException(nameof(City), cityId);
        }

        var cinema = new Cinema()
        {
            Name = cinemaName,
            City = city
        };
        

        await cinemaRepository.CreateAsync(cinema, cancellationToken);
    }

    public async Task<Cinema> GetCinemaAsync(int cinemaId, CancellationToken cancellationToken)
    {
        var cinemaRepository = _unitOfWork.GetRepository<Cinema>();
        var cinema =  await cinemaRepository.GetWithDetailsAsync(cinemaId, cancellationToken);
        if (cinema is null)
        {
            throw new EntityNotFoundException(nameof(Cinema), cinemaId);
        }

        return cinema;
    }

    public async Task<List<Cinema>> GetAllCinemasInCityAsync(int cityId, CancellationToken cancellationToken)
    {
        var cinemaRepository = _unitOfWork.GetRepository<Cinema>();
        return await cinemaRepository.GetByCityIdAsync(cityId, cancellationToken);
    }

    public async Task RenameAsync(int cinemaId, string cinemaName, CancellationToken cancellationToken)
    {
        var cinemaRepository = _unitOfWork.GetRepository<Cinema>();

        await cinemaRepository.RenameCinemaAsync(cinemaId, cinemaName, cancellationToken);
    }

    public async Task DeleteAsync(int cinemaId, CancellationToken cancellationToken)
    {
        var cinemaRepository = _unitOfWork.GetRepository<Cinema>();
        await cinemaRepository.DeleteAsync(cinemaId, cancellationToken);
    }
}
