using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Infrastructure.Persistence.Configuration;

public sealed class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("WarehouseLocations");
        builder.HasKey(location => location.Id);

        builder.Property(location => location.Code)
            .HasMaxLength(LocationValidator.CodeMaxLength)
            .IsRequired();

        builder.HasIndex(location => location.Code).IsUnique();

        builder.Property(location => location.Name)
            .HasColumnType("citext")
            .HasMaxLength(LocationValidator.NameMaxLength)
            .IsRequired();

        builder.HasIndex(location => location.Name).IsUnique();

        builder.HasOne(l => l.Warehouse)
            .WithMany()
            .HasForeignKey(l => l.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.LocationType)
            .WithMany()
            .HasForeignKey(l => l.LocationTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.ParentLocation)
            .WithMany(l => l.Children)
            .HasForeignKey(l => l.ParentLocationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
