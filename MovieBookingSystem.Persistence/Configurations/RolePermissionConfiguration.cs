using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Enums;

namespace MovieBookingSystem.Persistence.Configurations;

public class RolePermissionConfiguration(AuthorizationOptions authOptions) : IEntityTypeConfiguration<RolePermission>
{
    private readonly AuthorizationOptions _authorizationOptions = authOptions;

    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.HasKey(x => new { x.RoleId, x.PermissionId });

        builder.HasData(ParseRolePermissions());
    }

    private RolePermission[] ParseRolePermissions()
    {
        return _authorizationOptions.RolePermissions
            .SelectMany(rp => rp.Permissions
                .Select(p => new RolePermission
                {
                    RoleId = (int)Enum.Parse<RoleType>(rp.Role),
                    PermissionId = (int)Enum.Parse<PermissionType>(p)
                })).ToArray();
    }
}
