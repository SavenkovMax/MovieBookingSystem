using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieBookingSystem.API.Mapping;
using MovieBookingSystem.API.Models.User;
using MovieBookingSystem.Domain.Interfaces.Services;

namespace MovieBookingSystem.API.Controllers;

[ApiController]
[Route("users")]
public class UsersController(IUserService userService) : ControllerBase
{
    private readonly IUserService _userService = userService;

    [Authorize(Policy = "UserAdministration")]
    [HttpGet("{userId:int}/account_info")]
    public async Task<IResult> GetAccountDetails(
    int userId,
    CancellationToken cancellationToken)
    {
        var user = await _userService.GetAccountInfoAsync(userId, cancellationToken);
        var response = new GetUserInfoResponse(userId, user.Name, user.Email, user.Phone);

        return Results.Ok(response);
    }

    [Authorize(Policy = "UserAdministration")]
    [HttpGet("{userId:int}")]
    public async Task<IResult> GetUserDetails(
        int userId,
        CancellationToken cancellationToken)
    {
        var user = await _userService.GetAccountFullInfoAsync(userId, cancellationToken);
        var response = user.GetFullDetails();

        return Results.Ok(response);
    }


    [HttpPost("register")]
    public async Task<IResult> Register(
        IValidator<RegisterUserRequest> validator,
        [FromBody] RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        await _userService.RegisterAsync(request.Name, request.Password, request.Email, cancellationToken);

        return Results.Ok();
    }

    [HttpPost("login")]
    public async Task<IResult> Login(
        IValidator<LoginUserRequest> validator,
        [FromBody] LoginUserRequest request,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var token = await _userService.LoginAsync(request.Email, request.Password, cancellationToken);
        HttpContext.Response.Cookies.Append("token", token);

        return Results.Ok();
    }

    [Authorize(Policy = "AccountManage")]
    [HttpPatch("{userId:int}")]
    public async Task<IResult> AddPhone(
        int userId,
        IValidator<AddPhoneRequest> validator,
        [FromBody] AddPhoneRequest request,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        await _userService.AddPhoneAsync(userId, request.Phone, cancellationToken);
        return Results.NoContent();
    }

    [Authorize(Policy = "UserAdministration")]
    [HttpDelete("{userId:int}")]
    public async Task<IResult> DeleteUserAccount(
        int userId,
        CancellationToken cancellationToken)
    {
        await _userService.DeleteAsync(userId, cancellationToken);

        return Results.Ok();
    }
}
