using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Exceptions;
using MovieBookingSystem.Domain.Interfaces;
using MovieBookingSystem.Domain.Interfaces.Services;

namespace MovieBookingSystem.Application.Services;

public class ShowScheduleService : IShowScheduleService
{
    private readonly IUnitOfWork _unitOfWork;

    public ShowScheduleService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task ScheduleShowAsync(
        DateTime startTime,
        DateTime endTime,
        int hallId,
        int movieId,
        CancellationToken cancellationToken)
    {
        var cinemaHallRepository = _unitOfWork.GetRepository<CinemaHall>();
        var movieRepository = _unitOfWork.GetRepository<Movie>();
        var showRepository = _unitOfWork.GetRepository<Show>();

        var cinemaHall = await cinemaHallRepository.GetByIdAsync(hallId, null, true, cancellationToken);
        if (cinemaHall is null)
        {
            throw new EntityNotFoundException(nameof(CinemaHall), hallId);
        }

        var movie = await movieRepository.GetByIdAsync(movieId, null, true, cancellationToken);
        if (movie is null)
        {
            throw new EntityNotFoundException(nameof(Movie), movieId);
        }

        var show = new Show()
        {
            StartTime = startTime,
            EndTime = endTime,
            Movie = movie,
            CinemaHall = cinemaHall
        };

        await showRepository.CreateAsync(show, cancellationToken);
    }

    public async Task<Show> GetShowDetails(int showId, CancellationToken cancellationToken)
    {
        var showRepository = _unitOfWork.GetRepository<Show>();
        var show = await showRepository.GetByIdAsync(showId, includeProperties: "CinemaHall,Movie,Seats",
            cancellationToken: cancellationToken);

        if (show is null)
        {
            throw new EntityNotFoundException(nameof(Show), showId);
        }

        return show;
    }
}
