using Microsoft.EntityFrameworkCore;
using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Exceptions;
using MovieBookingSystem.Domain.Interfaces;
using MovieBookingSystem.Domain.Interfaces.Services;

namespace MovieBookingSystem.Application.Services;

public class SeatAllocationService : ISeatAllocationService
{
    private readonly IUnitOfWork _unitOfWork;

    public SeatAllocationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<Seat>> GetAvailableSeatsAsync(int showId, CancellationToken cancellationToken)
    {
        var showRepository = _unitOfWork.GetRepository<Show>();
        var show = await showRepository.GetByIdAsync(showId);

        if (show is null)
        {
            throw new Exception("Entity not found");
        }

        var seats = show.Seats;

        return seats.Where(s => !s.IsReserved).ToList();
    }

    public async Task<bool> ReserveSeatsAsync(
        int showId, 
        List<int> seatIds,
        int userId, 
        CancellationToken cancellationToken)
    {
        var showRepository = _unitOfWork.GetRepository<Show>();
        var show = await showRepository.GetByIdAsync(showId, cancellationToken : cancellationToken);

        if (show is null)
        {
            throw new Exception("Entity not found");
        }

        var seatsToReserve = show.Seats.Where(s => seatIds.Contains(s.Id)).ToList();

        if (seatsToReserve.Any(s => s.IsReserved))
        {
            return false;
        }

        foreach(var seat in seatsToReserve)
        {
            seat.IsReserved = true;
            seat.ReservedBy = userId;
        }

        try
        {
            //await showRepository.UpdateAsync(show, cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return await ReserveSeatsAsync(showId, seatIds, userId, cancellationToken);
        }
    }

    public async Task ReleaseSeatsAsync(int showId, List<int> seatIds, CancellationToken cancellationToken)
    {
        var showRepository = _unitOfWork.GetRepository<Show>();
        var show = await showRepository.GetByIdAsync(showId, cancellationToken : cancellationToken);
        
        if (show is null)
        {
            throw new EntityNotFoundException(nameof(Show), showId);
        }

        var seatsToRelease = show.Seats.Where(s => seatIds.Contains(s.Id));

        foreach (var seat in seatsToRelease)
        {
            seat.IsReserved = false;
            seat.ReservedBy = null;
        }
    }
}
