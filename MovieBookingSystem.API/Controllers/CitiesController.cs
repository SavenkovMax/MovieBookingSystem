using Microsoft.AspNetCore.Authorization;
using MovieBookingSystem.API.Mapping;
using Microsoft.AspNetCore.Mvc;
using MovieBookingSystem.API.Models.City;
using MovieBookingSystem.Domain.Interfaces.Services;
using FluentValidation;

namespace MovieBookingSystem.API.Controllers;

[ApiController]
[Route("cities")]
public class CitiesController(ICityService cityService) : ControllerBase
{
    private readonly ICityService _cityService = cityService;

    [HttpGet]
    public async Task<IResult> GetAllCities(CancellationToken cancellationToken)
    {
        var cities = await _cityService.GetAllCitiesAsync(cancellationToken);

        return Results.Ok(cities.ToCityResponses());
    }

    [HttpGet("{cityId:int}")]
    public async Task<IResult> GetCity(int cityId,  CancellationToken cancellationToken)
    {
        var city = await _cityService.GetCityAsync(cityId, cancellationToken);

        return Results.Ok(city.ToCityResponse());
    }

    [HttpGet("{cityId:int}/cinemas")]
    public async Task<IResult> GetCinemas(int cityId, CancellationToken cancellationToken)
    {
        var cinemas = await _cityService.GetCinemasAsync(cityId, cancellationToken);

        return Results.Ok(cinemas.ToCinemaResponses());
    }

    [Authorize(Policy = "UserAdministration")]
    [HttpPost]
    public async Task<IResult> AddCity(
        IValidator<AddCityRequest> validator,
        [FromBody] AddCityRequest request,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        await _cityService.AddCityAsync(request.CityName, cancellationToken);
        return Results.Created();
    }

    [Authorize(Policy = "UserAdministration")]
    [HttpDelete("{cityId:int}")]
    public async Task<IResult> DeleteCity(int cityId, CancellationToken cancellationToken)
    {
        await _cityService.DeleteAsync(cityId, cancellationToken);
        return Results.NoContent();
    }
}
