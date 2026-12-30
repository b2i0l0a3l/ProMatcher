using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProMatcher.Core.Entities;

namespace ProMatcher.Infrasturcture.persistence.Config;

public class AvailabilitySlotConfiguration : IEntityTypeConfiguration<AvailabilitySlot>
{
    public void Configure(EntityTypeBuilder<AvailabilitySlot> builder)
    {
        builder.ToTable("AvailabilitySlots", t =>
        {
            t.HasCheckConstraint("CK_AvailabilitySlots_EndAt", "[EndAt] > [StartAt]");
        });

        builder.HasKey(a => a.Id);

        builder.Property(a => a.StartAt)
            .IsRequired();

        builder.Property(a => a.EndAt)
            .IsRequired();

        builder.Property(a => a.IsAvailable)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasOne(a => a.Provider)
            .WithMany(pp => pp.AvailabilitySlots)
            .HasForeignKey(a => a.ProviderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
