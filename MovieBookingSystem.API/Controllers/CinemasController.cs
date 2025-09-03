using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieBookingSystem.API.Mapping;
using MovieBookingSystem.API.Models.Cinema;
using MovieBookingSystem.Domain.Interfaces.Services;

namespace MovieBookingSystem.API.Controllers;

[ApiController]
[Route("cinemas")]
public class CinemasController(
    ICinemaService cinemaService,
    ICinemaHallService cinemaHallService) : ControllerBase
{
    private readonly ICinemaService _cinemaService = cinemaService;
    private readonly ICinemaHallService _cinemaHallService = cinemaHallService;

    [HttpGet("{cinemaId:int}")]
    public async Task<IResult> GetCinema(int cinemaId, CancellationToken cancellationToken)
    {
        var cinema = await _cinemaService.GetCinemaAsync(cinemaId, cancellationToken);

        return Results.Ok(cinema.ToCinemaResponse());
    }

    [HttpGet("{cinemaId:int}/halls")]
    public async Task<IResult> GetCinemaHalls(int cinemaId, CancellationToken cancellationToken)
    {
        var cinemaHalls = await _cinemaHallService.GetHallsByCinemaIdAsync(cinemaId, cancellationToken);

        return Results.Ok(cinemaHalls.ToCinemaHallResponses());
    }

    [Authorize(Policy = "CinemaManage")]
    [HttpPost]
    public async Task<IResult> AddCinemaToCity(
        [FromBody] AddCinemaToCityRequest request,
        CancellationToken cancellationToken)
    {
        await _cinemaService.AddCinemaToCityAsync(request.CityId, request.CinemaName, cancellationToken);
        return Results.Created();
    }

    [Authorize(Policy = "CinemaManage")]
    [HttpPatch]
    public async Task<IResult> UpdateCinemaName(
        [FromBody] RenameCinemaRequest request,
        CancellationToken cancellationToken)
    {
        await _cinemaService.RenameAsync(request.Id, request.Name, cancellationToken);

        return Results.NoContent();
    }

    [Authorize(Policy = "CinemaManage")]
    [HttpDelete("{cinemaId:int}")]
    public async Task<IResult> DeleteCinema(int cinemaId, CancellationToken cancellationToken)
    {
        await _cinemaService.DeleteAsync(cinemaId, cancellationToken);

        return Results.NoContent();
    }
}
