using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProMatcher.Core.Entities;

namespace ProMatcher.Infrasturcture.persistence.Config;

public class ProviderOfferConfiguration : IEntityTypeConfiguration<ProviderOffer>
{
    public void Configure(EntityTypeBuilder<ProviderOffer> builder)
    {
        builder.ToTable("ProviderOffers", t =>
        {
            t.HasCheckConstraint("CK_ProviderOffers_Status", "[Status] between 1 and 4");
        });

        builder.HasKey(po => po.Id);

        builder.HasIndex(po => new { po.RequestId, po.ProviderId })
            .IsUnique();

        builder.Property(po => po.Price)
            .HasPrecision(10, 2);

        builder.Property(po => po.EstimatedDuration)
            .IsRequired();

        builder.Property(po => po.Message);

        builder.Property(po => po.Status)
            .IsRequired();

        builder.Property(po => po.CreatedAt)
            .IsRequired();

        builder.HasOne(po => po.Request)
            .WithMany(sr => sr.Offers)
            .HasForeignKey(po => po.RequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(po => po.Provider)
            .WithMany(pp => pp.Offers)
            .HasForeignKey(po => po.ProviderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
