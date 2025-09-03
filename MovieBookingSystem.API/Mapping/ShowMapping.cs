using MovieBookingSystem.API.Models.Show;
using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.API.Mapping;

public static class ShowMapping
{
    public static GetShowDetailsResponse ToShowDetailsResponse(this Show show)
    {
        var response = new GetShowDetailsResponse(show.Id, show.StartTime, show.EndTime,
            show.CinemaHall.Id, show.Movie.Id, show.Seats.Select(x => x.Id).ToArray());

        return response;
    }

    public static List<GetShowDetailsResponse> ToShowDetailsResponses(this ICollection<Show> shows)
    {
        List<GetShowDetailsResponse> responses = [];
        foreach (var show in shows)
        {
            var response = new GetShowDetailsResponse(show.Id, show.StartTime, show.EndTime,
                show.CinemaHall.Id, show.Movie.Id, show.Seats.Select(x => x.Id).ToArray());
            responses.Add(response);
        }

        return responses;
    }
}
