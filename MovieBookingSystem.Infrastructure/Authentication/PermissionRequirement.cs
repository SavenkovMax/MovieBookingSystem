using Microsoft.AspNetCore.Authorization;
using MovieBookingSystem.Domain.Enums;

namespace MovieBookingSystem.Infrastructure.Authentication;

public class PermissionRequirement(PermissionType[] permissions) : IAuthorizationRequirement
{
    public PermissionType[] Permissions { get; set; } = permissions;
}
