using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MovieBookingSystem.Domain.Enums;
using MovieBookingSystem.Infrastructure.Authentication;
using System.Text;

namespace MovieBookingSystem.API.Extensions;

public static class ApiExtensions
{
    public static void AddApiAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtOptions = configuration.GetSection(nameof(JwtOptions)).Get<JwtOptions>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.TokenValidationParameters = new()
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtOptions.SecretKey))
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        context.Token = context.Request.Cookies["token"];
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy("MovieRead", policy =>
            {
                policy.Requirements.Add(new PermissionRequirement([PermissionType.MovieRead]));
            })
            .AddPolicy("MovieCreate", policy =>
            {
                policy.Requirements.Add(new PermissionRequirement([PermissionType.MovieCreate]));
            })
            .AddPolicy("AccountManage", policy =>
            {
                policy.Requirements.Add(new PermissionRequirement([PermissionType.AccountManage]));
            })
            .AddPolicy("BookingCreate", policy =>
            {
                policy.Requirements.Add(new PermissionRequirement([PermissionType.BookingCreate]));
            })        
            .AddPolicy("BookingCancelOwn", policy =>
            {
                policy.Requirements.Add(new PermissionRequirement([PermissionType.BookingCancelOwn]));
            })        
            .AddPolicy("BookingCancelAny", policy =>
            {
                policy.Requirements.Add(new PermissionRequirement([PermissionType.BookingCancelAny]));
            })
            .AddPolicy("CinemaManage", policy =>
            {
                policy.Requirements.Add(new PermissionRequirement([PermissionType.CinemaManage]));
            })
            .AddPolicy("UserAdministration", policy =>
            {
                policy.Requirements.Add(new PermissionRequirement([PermissionType.UserAdministration]));
            });
    }
}
