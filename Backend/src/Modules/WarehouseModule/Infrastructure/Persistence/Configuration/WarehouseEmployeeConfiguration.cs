using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;

namespace WarehouseModule.Infrastructure.Persistence.Configuration;

public sealed class WarehouseEmployeeConfiguration : IEntityTypeConfiguration<WarehouseEmployee>
{
    public void Configure(EntityTypeBuilder<WarehouseEmployee> builder)
    {
        builder.ToTable("WarehouseEmployees");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.UserId)
            .IsRequired();

        builder.HasIndex(e => new { e.WarehouseId, e.UserId })
            .IsUnique()
            .HasFilter($"\"Status\" <> {(int)WarehouseEmployeeStatus.Ended}");

        builder.HasOne(e => e.Warehouse)
            .WithMany()
            .HasForeignKey(e => e.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.WarehousePosition)
            .WithMany()
            .HasForeignKey(e => e.WarehousePositionId) 
            .OnDelete(DeleteBehavior.Restrict);

    }
}
