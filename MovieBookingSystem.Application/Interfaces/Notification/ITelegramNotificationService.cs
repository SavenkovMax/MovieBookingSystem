using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.Application.Interfaces.Notification;

public interface ITelegramNotificationService
{
    Task SendNewMovieNotificationAsync(Movie movie);
}
