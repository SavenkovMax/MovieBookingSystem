using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.Persistence.Configurations;

internal class CinemaConfiguration : IEntityTypeConfiguration<Cinema>
{
    public void Configure(EntityTypeBuilder<Cinema> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).HasMaxLength(100);

        builder
            .HasMany(x => x.Halls)
            .WithOne(x => x.Cinema);
    }
}
