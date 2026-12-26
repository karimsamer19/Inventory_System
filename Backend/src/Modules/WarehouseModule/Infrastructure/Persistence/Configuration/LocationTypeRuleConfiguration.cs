using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Infrastructure.Persistence.Configuration;

public sealed class LocationTypeRuleConfiguration : IEntityTypeConfiguration<LocationTypeRule>
{
    public void Configure(EntityTypeBuilder<LocationTypeRule> builder)
    {
        builder.ToTable("LocationTypeRules");
        builder.HasKey(r => new { r.ParentTypeId, r.ChildTypeId });

        // The parent relationship is configured in LocationTypeConfiguration
        builder.HasOne<LocationType>()
            .WithMany()
            .HasForeignKey(r => r.ChildTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}