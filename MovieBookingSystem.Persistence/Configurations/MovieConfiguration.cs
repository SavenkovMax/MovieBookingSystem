using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.Persistence.Configurations;

internal class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title).HasMaxLength(100);
        builder.Property(x => x.Language).HasMaxLength(30);

        builder
            .HasMany(x => x.Shows)
            .WithOne(x => x.Movie);
    }
}
