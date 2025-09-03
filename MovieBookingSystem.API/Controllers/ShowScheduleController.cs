using Microsoft.AspNetCore.Mvc;
using MovieBookingSystem.API.Models.Show;
using MovieBookingSystem.API.Mapping;
using MovieBookingSystem.Domain.Interfaces.Services;

namespace MovieBookingSystem.API.Controllers;

[ApiController]
[Route("shows")]
public class ShowScheduleController(IShowScheduleService scheduleService) : ControllerBase
{
    private readonly IShowScheduleService _scheduleService = scheduleService;

    [HttpGet("{showId:int}")]
    public async Task<IResult> GetShowDetails(
        int showId,
        CancellationToken cancellationToken)
    {
        var show = await _scheduleService.GetShowDetails(showId, cancellationToken);

        return Results.Ok(show.ToShowDetailsResponse());
    }

    [HttpPost]
    public async Task<IResult> ScheduleShow(
        [FromBody] ScheduleShowRequest request,
        CancellationToken cancellationToken)
    {
        await _scheduleService.ScheduleShowAsync(request.StartTime, request.EndTime,
            request.HallId, request.MovieId, cancellationToken);

        return Results.Created();
    }
}
