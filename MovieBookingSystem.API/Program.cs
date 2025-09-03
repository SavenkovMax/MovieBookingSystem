using FluentValidation;
using Microsoft.AspNetCore.CookiePolicy;
using MovieBookingSystem.API.Extensions;
using MovieBookingSystem.API.Middleware;
using MovieBookingSystem.Application.Extensions;
using MovieBookingSystem.Infrastructure.Authentication;
using MovieBookingSystem.Infrastructure.Extensions;
using MovieBookingSystem.Persistence;
using MovieBookingSystem.Persistence.Extensions;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;
var configuration = builder.Configuration;

services.AddMemoryCache();

services.AddProblemDetails(configure =>
{
    configure.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions.TryAdd("requestId", context.HttpContext.TraceIdentifier);
    };
});

services.AddExceptionHandler<ValidationExceptionHandler>();
services.AddExceptionHandler<GlobalExceptionHandler>();
services.AddValidatorsFromAssembly(typeof(Program).Assembly, includeInternalTypes: true);

services.AddControllers();
services.AddOpenApi();
services.AddApiAuthentication(configuration);

services.AddSwaggerGen();

services.Configure<JwtOptions>(configuration.GetSection(nameof(JwtOptions)));
services.Configure<AuthorizationOptions>(configuration.GetSection(nameof(AuthorizationOptions)));

services
    .AddPersistence(configuration)
    .AddApplication()
    .AddInfrastructure();

var app = builder.Build();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCookiePolicy(new CookiePolicyOptions
{
    MinimumSameSitePolicy = SameSiteMode.Strict,
    HttpOnly = HttpOnlyPolicy.Always,
    Secure = CookieSecurePolicy.Always
});

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
