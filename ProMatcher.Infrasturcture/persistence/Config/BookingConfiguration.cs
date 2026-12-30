using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProMatcher.Core.Entities;

namespace ProMatcher.Infrasturcture.persistence.Config;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings", t =>
        {
            t.HasCheckConstraint("CK_Bookings_Status", "[Status] between 1 and 4");
        });

        builder.HasKey(b => b.Id);

        builder.HasIndex(b => b.OfferId)
            .IsUnique();

        builder.Property(b => b.ScheduledStart)
            .IsRequired();

        builder.Property(b => b.ScheduledEnd)
            .IsRequired();

        builder.Property(b => b.Status)
            .IsRequired();
        builder.Property(b => b.CompletedAt);

        builder.Property(b => b.CreatedAt)
            .IsRequired();

        builder.HasOne(b => b.Offer)
            .WithOne(po => po.Booking)
            .HasForeignKey<Booking>(b => b.OfferId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
