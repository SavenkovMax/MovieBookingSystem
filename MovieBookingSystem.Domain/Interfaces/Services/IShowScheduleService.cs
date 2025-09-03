using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.Domain.Interfaces.Services;

public interface IShowScheduleService
{
    Task ScheduleShowAsync(
        DateTime startTime,
        DateTime endTime,
        int hallId,
        int movieId,
        CancellationToken cancellationToken = default);

    Task<Show> GetShowDetails(int showId, CancellationToken cancellationToken = default);
}
