using MovieBookingSystem.Application.Interfaces.Notification;
using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Exceptions;
using MovieBookingSystem.Domain.Interfaces;
using MovieBookingSystem.Domain.Interfaces.Services;
using MovieBookingSystem.Persistence.Extensions;
using System.Transactions;

namespace MovieBookingSystem.Application.Services;

public class BookingService : IBookingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISeatAllocationService _seatAllocationService;

    public BookingService(
        IUnitOfWork unitOfWork,
        ISeatAllocationService seatAllocationService)
    {
        _unitOfWork = unitOfWork;
        _seatAllocationService = seatAllocationService;
    }

    //public async Task<Booking> CreateBookingAsync(
    //    int userId,
    //    int showId,
    //    List<int> seatIds,
    //    CancellationToken cancellationToken)
    //{
    //    using var transaction = new TransactionScope();

    //    if (!await _seatAllocationService.ReserveSeatsAsync(showId, seatIds, userId, cancellationToken))
    //    {
    //        throw new InvalidOperationException("Selected seats are not available");
    //    }

    //    var bookingRepository = _unitOfWork.GetRepository<Booking>();

    //    var booking = new Booking()
    //    {
    //        NumberOfSeats = seatIds.Count,
    //        TimeStamp = DateTime.UtcNow,
    //        Status = BookingStatus.Pending,
    //    };

    //    await bookingRepository.CreateAsync(booking, cancellationToken);

    //    var payment = await _paymentService.ProcessPaymentAsync(booking.Id, PaymentMethod.CreditCard, cancellationToken);

    //    if (payment.Status == PaymentStatus.Completed)
    //    {
    //        booking.Status = BookingStatus.Confirmed;
    //        await bookingRepository.UpdateAsync(booking);

    //        await _notificationService.SendBookingConfirmationAsync(booking);
    //    }
    //    else
    //    {
    //        await _seatAllocationService.ReleaseSeatsAsync(showId, seatIds, cancellationToken);
    //    }

    //    transaction.Complete();
    //    return booking;
    //}

    public async Task CancelBookingAsync(int bookingId, CancellationToken cancellationToken)
    {
        var bookingRepository = _unitOfWork.GetRepository<Booking>();

        await bookingRepository.ChangeStatusAsync(bookingId, BookingStatus.Cancelled, cancellationToken);
    }

    public async Task<Booking> GetBookingDetailsAsync(int bookingId, CancellationToken cancellationToken)
    {
        var bookingRepository = _unitOfWork.GetRepository<Booking>();
        var booking = await bookingRepository.GetByIdAsync(
            bookingId, 
            includeProperties: "Show,User,Seats,Payment",
            tracking: false,
            cancellationToken: cancellationToken);

        if (booking is null)
        {
            throw new EntityNotFoundException(nameof(Booking), bookingId);
        }

        return booking;
    }
}
