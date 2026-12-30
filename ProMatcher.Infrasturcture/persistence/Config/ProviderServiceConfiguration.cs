using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProMatcher.Core.Entities;

namespace ProMatcher.Infrasturcture.persistence.Config;

public class ProviderServiceConfiguration : IEntityTypeConfiguration<ProviderService>
{
    public void Configure(EntityTypeBuilder<ProviderService> builder)
    {
        builder.ToTable("ProviderServices");

        builder.HasKey(ps => new { ps.ProviderId, ps.ServiceId });

        builder.Property(ps => ps.BasePrice)
            .HasPrecision(10, 2);

        builder.Property(ps => ps.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasOne(ps => ps.Provider)
            .WithMany(pp => pp.ProviderServices)
            .HasForeignKey(ps => ps.ProviderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ps => ps.Service)
            .WithMany(s => s.ProviderServices)
            .HasForeignKey(ps => ps.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
