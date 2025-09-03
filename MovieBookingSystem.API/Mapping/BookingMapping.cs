using MovieBookingSystem.API.Models.Booking;
using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.API.Mapping;

public static class BookingMapping
{
    public static GetBookingResponse ToBookingResponse(this Booking booking)
    {
        var response = new GetBookingResponse(
            booking.Id, booking.NumberOfSeats, booking.TimeStamp,
            booking.Status.ToString(), booking.Show.Id, booking.User.Id,
            booking.Seats.Select(x => x.Id).ToArray(), booking.Payment.Id);

        return response;
    }
}
