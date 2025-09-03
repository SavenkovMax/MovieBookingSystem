using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Exceptions;
using MovieBookingSystem.Domain.Interfaces;
using MovieBookingSystem.Domain.Interfaces.Services;
using MovieBookingSystem.Persistence.Extensions;

namespace MovieBookingSystem.Application.Services;

public class CinemaHallService(IUnitOfWork unitOfWork) : ICinemaHallService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<CinemaHall> GetHallAsync(int hallId, CancellationToken cancellationToken)
    {
        var cinemaHallRepository = _unitOfWork.GetRepository<CinemaHall>();
        var hall = await cinemaHallRepository.GetByIdAsync(hallId, "Cinema,Shows", false, cancellationToken);
        if (hall is null)
        {
            throw new EntityNotFoundException(nameof(CinemaHall), hallId);
        }
        return hall;
    }

    public async Task AddHallToCinemaAsync(
        int cinemaId,
        string name,
        int totalSeats,
        CancellationToken cancellationToken)
    {
        var cinemaRepository = _unitOfWork.GetRepository<Cinema>();
        var cinemaHallRepository = _unitOfWork.GetRepository<CinemaHall>();

        var cinema = await cinemaRepository.GetByIdAsync(cinemaId, null, tracking : true, cancellationToken);

        if (cinema is null)
        {
            throw new EntityNotFoundException(nameof(Cinema), cinemaId);
        }

        var cinemaHall = new CinemaHall()
        {
            Name = name,
            TotalSeats = totalSeats,
            Cinema = cinema
        };

        await cinemaHallRepository.CreateAsync(cinemaHall, cancellationToken);
    }

    public async Task<List<CinemaHall>> GetHallsByCinemaIdAsync(int cinemaId, CancellationToken cancellationToken )
    {
        var hallRepository = _unitOfWork.GetRepository<CinemaHall>();

        return await hallRepository.GetByCinemaIdAsync(cinemaId, cancellationToken);
    }

    public async Task DeleteAsync(int hallId, CancellationToken cancellationToken)
    {
        var hallRepository = _unitOfWork.GetRepository<CinemaHall>();
        await hallRepository.DeleteAsync(hallId, cancellationToken);
    }
}
