using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProMatcher.Core.Entities;

namespace ProMatcher.Infrasturcture.persistence.Config;

public class ServiceRequestConfiguration : IEntityTypeConfiguration<ServiceRequest>
{
    public void Configure(EntityTypeBuilder<ServiceRequest> builder)
    {
        builder.ToTable("ServiceRequests", t =>
        {
            t.HasCheckConstraint("Ck_ServiceRequests_BudgetMin", "[BudgetMin]  is null or [BudgetMin] > 0");
            t.HasCheckConstraint("Ck_ServiceRequests_BudgetMax", "[BudgetMax] is null or [BudgetMax] > 0 ");
        });

        builder.HasKey(sr => sr.Id);

        builder.Property(sr => sr.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(sr => sr.Description)
            .IsRequired().HasMaxLength(800);

        builder.Property(sr => sr.BudgetMin)
            .HasPrecision(10, 2);

        builder.Property(sr => sr.BudgetMax)
            .HasPrecision(10, 2);

        builder.Property(sr => sr.PreferredDate);

        builder.Property(sr => sr.Status)
            .IsRequired();

        builder.Property(sr => sr.CreatedAt)
            .IsRequired();

        builder.HasOne(sr => sr.Customer)
            .WithMany(u => u.ServiceRequests)
            .HasForeignKey(sr => sr.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sr => sr.Service)
            .WithMany(s => s.ServiceRequests)
            .HasForeignKey(sr => sr.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sr => sr.City)
            .WithMany(c => c.ServiceRequests)
            .HasForeignKey(sr => sr.CityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
