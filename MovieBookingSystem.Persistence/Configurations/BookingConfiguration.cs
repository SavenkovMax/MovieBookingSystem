using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.Persistence.Configurations;

internal class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder
            .HasOne(x => x.Show)
            .WithMany();

        builder
            .HasMany(x => x.Seats)
            .WithMany();

        builder
            .HasOne(x => x.Payment)
            .WithOne(x => x.Booking)
            .HasForeignKey<Payment>("BookingId");

        builder
            .HasOne(x => x.User)
            .WithMany(x => x.Bookings);
    }
}
