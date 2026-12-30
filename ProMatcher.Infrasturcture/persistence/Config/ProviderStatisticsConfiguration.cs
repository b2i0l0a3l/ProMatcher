using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProMatcher.Core.Entities;

namespace ProMatcher.Infrasturcture.persistence.Config;

public class ProviderStatisticsConfiguration : IEntityTypeConfiguration<ProviderStatistics>
{
    public void Configure(EntityTypeBuilder<ProviderStatistics> builder)
    {
        builder.ToTable("ProviderStatistics");

        builder.HasKey(ps => ps.ProviderId);

        builder.Property(ps => ps.TotalBookings)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(ps => ps.CompletedBookings)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(ps => ps.CancelledBookings)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(ps => ps.CompletionRate)
            .HasPrecision(5, 2);

        builder.Property(ps => ps.CancellationRate)
            .HasPrecision(5, 2);

        builder.Property(ps => ps.TotalReviews)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(ps => ps.AverageRating)
            .HasPrecision(3, 2);

        builder.Property(ps => ps.UpdatedAt)
            .IsRequired();

        builder.HasOne(ps => ps.Provider)
            .WithOne(pp => pp.Statistics)
            .HasForeignKey<ProviderStatistics>(ps => ps.ProviderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
