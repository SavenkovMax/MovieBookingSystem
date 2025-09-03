using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieBookingSystem.API.Mapping;
using MovieBookingSystem.Domain.Interfaces.Services;

namespace MovieBookingSystem.API.Controllers;

[ApiController]
[Route("bookings")]
public class BookingController(
    IBookingService bookingService,
    ISeatAllocationService seatAllocationService) : ControllerBase
{
    private readonly IBookingService _bookingService = bookingService;
    private readonly ISeatAllocationService _seatAllocationService = seatAllocationService;

    [HttpGet("{bookingId:int}")]
    public async Task<IResult> GetBookingDetails(int bookingId, CancellationToken cancellationToken)
    {
        var booking = await _bookingService.GetBookingDetailsAsync(bookingId, cancellationToken);

        return Results.Ok(booking.ToBookingResponse());
    }

    [Authorize(Policy = "BookingCancelOwn")]
    [HttpPatch("{bookingId:int}")]
    public async Task<IResult> CancelBooking(int bookingId, CancellationToken cancellationToken)
    {
        await _bookingService.CancelBookingAsync(bookingId, cancellationToken);

        return Results.NoContent();
    }
}
