using MovieBookingSystem.API.Models.Cinema;
using MovieBookingSystem.API.Models.CinemaHall;
using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.API.Mapping;

public static class CinemaHallMapping
{
    public static GetCinemaHallResponse ToCinemaHallResponse(this CinemaHall hall)
    {
        var response = new GetCinemaHallResponse(hall.Id, hall.Name, hall.TotalSeats,
            hall.Cinema.Id, hall.Shows.Select(x => x.Id).ToArray());

        return response;
    }

    public static List<GetCinemaHallResponse> ToCinemaHallResponses(this ICollection<CinemaHall> halls)
    {
        List<GetCinemaHallResponse> responses = [];
        foreach (var hall in halls)
        {
            responses.Add(ToCinemaHallResponse(hall));
        }

        return responses;
    }
}