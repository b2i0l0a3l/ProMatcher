using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProMatcher.Core.Entities;

namespace ProMatcher.Infrasturcture.persistence.Config;

public class ProviderServiceListingConfiguration : IEntityTypeConfiguration<ProviderServiceListing>
{
    public void Configure(EntityTypeBuilder<ProviderServiceListing> builder)
    {
        builder.ToTable("ProviderServiceListings");

        builder.HasKey(psl => psl.Id);

        builder.Property(psl => psl.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(psl => psl.Description);

        builder.Property(psl => psl.Price)
            .HasPrecision(10, 2);

        builder.Property(psl => psl.EstimatedDurationMinutes)
            .IsRequired();

        builder.Property(psl => psl.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasOne(psl => psl.Provider)
            .WithMany(pp => pp.ServiceListings)
            .HasForeignKey(psl => psl.ProviderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(psl => psl.Service)
            .WithMany(s => s.ServiceListings)
            .HasForeignKey(psl => psl.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
