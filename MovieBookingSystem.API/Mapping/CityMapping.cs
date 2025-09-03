using MovieBookingSystem.API.Models.City;
using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.API.Mapping;

public static class CityMapping
{
    public static GetCityResponse ToCityResponse(this City city)
    {
        var response = new GetCityResponse(city.Id, city.Name, city.Cinemas.Select(x => x.Id).ToArray());
        return response;
    } 
    
    public static List<GetCityResponse> ToCityResponses(this ICollection<City> cities)
    {
        List<GetCityResponse> responses = [];
        foreach (var city in cities)
        {
            responses.Add(ToCityResponse(city));
        }
        return responses;
    }
}
