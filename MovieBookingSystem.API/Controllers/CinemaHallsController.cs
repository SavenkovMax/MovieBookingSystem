using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieBookingSystem.API.Mapping;
using MovieBookingSystem.API.Models.CinemaHall;
using MovieBookingSystem.Domain.Interfaces.Services;

namespace MovieBookingSystem.API.Controllers;

[Authorize(Policy = "CinemaManage")]
[ApiController]
[Route("cinemahalls")]
public class CinemaHallsController(ICinemaHallService cinemaHallService) : ControllerBase
{
    private readonly ICinemaHallService _cinemaHallService = cinemaHallService;

    [HttpGet("{hallId:int}")]
    public async Task<IResult> GetCinemaHall(int hallId, CancellationToken cancellationToken)
    {
        var hall = await _cinemaHallService.GetHallAsync(hallId, cancellationToken);

        return Results.Ok(hall.ToCinemaHallResponse());
    }

    [Authorize(Policy = "CinemaManage")]
    [HttpPost]
    public async Task<IResult> AddCinemaHall(
        [FromBody] AddCinemaHallRequest request,
        CancellationToken cancellationToken)
    {
        await _cinemaHallService.AddHallToCinemaAsync(request.CinemaId, request.Name, request.TotalSeats, cancellationToken);

        return Results.Created();
    }

    [Authorize(Policy = "CinemaManage")]
    [HttpDelete]
    public async Task<IResult> DeleteHall(int hallId, CancellationToken cancellationToken)
    {
        await _cinemaHallService.DeleteAsync(hallId, cancellationToken);
        return Results.NoContent();
    }
}
