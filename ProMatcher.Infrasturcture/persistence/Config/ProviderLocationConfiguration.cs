using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProMatcher.Core.Entities;

namespace ProMatcher.Infrasturcture.persistence.Config;

public class ProviderLocationConfiguration : IEntityTypeConfiguration<ProviderLocation>
{
    public void Configure(EntityTypeBuilder<ProviderLocation> builder)
    {
        builder.ToTable("ProviderLocations");

        builder.HasKey(pl => pl.Id);

        builder.HasIndex(pl => new { pl.ProviderId, pl.CityId })
            .IsUnique();

        builder.Property(pl => pl.Latitude)
            .HasPrecision(9, 6);

        builder.Property(pl => pl.Longitude)
            .HasPrecision(9, 6);

        builder.HasOne(pl => pl.Provider)
            .WithMany(pp => pp.Locations)
            .HasForeignKey(pl => pl.ProviderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pl => pl.City)
            .WithMany(c => c.ProviderLocations)
            .HasForeignKey(pl => pl.CityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
