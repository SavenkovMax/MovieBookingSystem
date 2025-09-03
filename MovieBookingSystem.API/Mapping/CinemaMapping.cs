using MovieBookingSystem.API.Models.Cinema;
using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.API.Mapping;

public static class CinemaMapping
{
    public static GetCinemaResponse ToCinemaResponse(this Cinema cinema)
    {
        var response = new GetCinemaResponse(cinema.Id, cinema.Name,
            cinema.City.Id, cinema.Halls.Select(x => x.Id).ToArray());
        return response;
    }

    public static List<GetCinemaResponse> ToCinemaResponses(this ICollection<Cinema> cinemas)
    {
        List<GetCinemaResponse> responses = [];
        foreach (var cinema in cinemas)
        {
            responses.Add(ToCinemaResponse(cinema));
        }

        return responses;
    }
}
