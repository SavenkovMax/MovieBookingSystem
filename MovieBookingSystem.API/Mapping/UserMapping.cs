using MovieBookingSystem.API.Models.User;
using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.API.Mapping;

public static class UserMapping
{
    public static GetUserFullDetailsResponse GetFullDetails(this User user)
    {
        var response = new GetUserFullDetailsResponse(user.Id, user.Name, user.Email,user.Phone, 
            user.Roles.Select(x => x.Name).ToArray(),
            user.Bookings.Select(x => x.Id).ToArray());

        return response;
    }
}
