using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.Application.Interfaces.Notification;

public interface IEmailNotificationService
{
    Task SendNewMovieNotificationAsync(Movie movie);
    Task SendEmailVerificationAsync();
    Task SendBookingConfirmationAsync(Booking booking);
    Task SendBookingCancellationAsync(Booking booking);
}
