using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Infrastructure.Persistence.Configuration;

public sealed class LocationTypeConfiguration : IEntityTypeConfiguration<LocationType>
{
    public void Configure(EntityTypeBuilder<LocationType> builder)
    {
        builder.ToTable("LocationTypes");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
            .HasMaxLength(LocationTypeValidator.NameMaxLength)
            .HasColumnType("citext")
            .IsRequired();
        builder.HasIndex(t => t.Name).IsUnique();

        builder.HasMany(t => t.AllowedChildren)
            .WithOne()
            .HasForeignKey(r => r.ParentTypeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}