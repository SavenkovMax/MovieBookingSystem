using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.Persistence.Configurations;

internal class CinemaHallConfiguration : IEntityTypeConfiguration<CinemaHall>
{
    public void Configure(EntityTypeBuilder<CinemaHall> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).HasMaxLength(100);

        builder
            .HasMany(x => x.Shows)
            .WithOne(x => x.CinemaHall);
    }
}
