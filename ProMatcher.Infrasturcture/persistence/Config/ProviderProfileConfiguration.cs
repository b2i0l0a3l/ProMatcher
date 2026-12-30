using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProMatcher.Core.Entities;

namespace ProMatcher.Infrasturcture.persistence.Config;

public class ProviderProfileConfiguration : IEntityTypeConfiguration<ProviderProfile>
{
    public void Configure(EntityTypeBuilder<ProviderProfile> builder)
    {
        builder.ToTable("ProviderProfiles", t =>
        {
            t.HasCheckConstraint("CK_ProviderProfiles_YearsOfExperience", "[YearsOfExperience] >= 0");
            t.HasCheckConstraint("CK_ProviderProfiles_CompletedJobs", "[CompletedJobs] >= 0");
        });

        builder.HasKey(pp => pp.UserId);
        builder.Property(pp => pp.Bio).HasMaxLength(500).IsRequired(false);

        builder.Property(pp => pp.YearsOfExperience)
            .IsRequired();

        builder.Property(pp => pp.IsVerified)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(pp => pp.AverageRating)
            .HasPrecision(3, 2);

        builder.Property(pp => pp.CompletedJobs)
            .IsRequired()
            .HasDefaultValue(0);

        builder.HasOne(pp => pp.User)
            .WithOne(u => u.ProviderProfile)
            .HasForeignKey<ProviderProfile>(pp => pp.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
