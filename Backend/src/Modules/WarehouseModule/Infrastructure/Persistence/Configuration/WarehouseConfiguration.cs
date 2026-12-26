using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Infrastructure.Persistence.Configuration;

public sealed class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("Warehouses");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Code)
            .HasMaxLength(WarehouseValidator.CodeMaxLength)
            .IsRequired();

        builder.HasIndex(w => w.Code).IsUnique();

        builder.Property(w => w.Name)
            .HasMaxLength(WarehouseValidator.NameMaxLength)
            .HasColumnType("citext")
            .IsRequired();

        builder.HasIndex(w => w.Name).IsUnique();

        builder.OwnsOne(w => w.Address, a =>
        {
            a.Property(x => x.Street).HasMaxLength(AddressValidator.StreetMaxLength);
            a.Property(x => x.City).HasMaxLength(AddressValidator.CityMaxLength);
            a.Property(x => x.State).HasMaxLength(AddressValidator.StateMaxLength);
            a.Property(x => x.Country).HasMaxLength(AddressValidator.CountryMaxLength);
            a.Property(x => x.PostalCode).HasMaxLength(AddressValidator.PostalCodeMaxLength);
        });

        builder.Navigation(w => w.Address).IsRequired();
    }
}
