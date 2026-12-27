using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Infrastructure.Persistence.Configuration;

public sealed class PositionConfiguration : IEntityTypeConfiguration<Position>
{
    public void Configure(EntityTypeBuilder<Position> builder)
    {
        builder.ToTable("WarehousePositions");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .HasMaxLength(PositionValidator.NameMaxLength)
            .HasColumnType("citext")
            .IsRequired();

        builder.HasIndex(p => p.Name).IsUnique();
    }
}
