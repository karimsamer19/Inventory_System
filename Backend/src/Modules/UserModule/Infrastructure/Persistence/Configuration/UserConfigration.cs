using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserModule.Domain.Entities;

namespace UserModule.Infrastructure.Persistence.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.OwnsOne(user => user.Address, address =>
        {
            address.Property(a => a.Country)
                .HasMaxLength(100);

            address.Property(a => a.City)
                .HasMaxLength(100);

            address.Property(a => a.Street)
                .HasMaxLength(200);

            address.Property(a => a.PostalCode)
                .HasMaxLength(20);
        });

        builder.Navigation(user => user.Address)
            .IsRequired(false);
    }
}