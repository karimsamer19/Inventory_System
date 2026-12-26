using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Infrastructure.Persistence.Configuration;

public sealed class WarehousePositionConfiguration : IEntityTypeConfiguration<WarehousePosition>
{
    public void Configure(EntityTypeBuilder<WarehousePosition> builder)
    {
        builder.ToTable("WarehousePositions");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .HasMaxLength(WarehousePositionValidator.NameMaxLength)
            .HasColumnType("citext")
            .IsRequired();

        builder.HasIndex(p => p.Name).IsUnique();
    }
}
