using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Persistence.Configurations;

namespace MovieBookingSystem.Persistence;

public class MovieBookingDbContext(
    DbContextOptions<MovieBookingDbContext> options,
    IOptions<AuthorizationOptions> authOptions) : DbContext(options)
{
    public DbSet<City> Cities { get; set; }
    public DbSet<Cinema> Cinemas { get; set; }
    public DbSet<CinemaHall> Halls { get; set; }
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Show> Shows { get; set; }
    public DbSet<Seat> Seats { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Coupon> Coupons { get; set; }
    public DbSet<Role> Roles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MovieBookingDbContext).Assembly);
        modelBuilder.ApplyConfiguration(new RolePermissionConfiguration(authOptions.Value));
    }
}
