using Aurelle.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aurelle.Data.Configurations;

public class DeliveryAddressConfiguration
    : IEntityTypeConfiguration<DeliveryAddress>
{
    public void Configure(EntityTypeBuilder<DeliveryAddress> builder)
    {
        builder.ToTable("DeliveryAddresses");

        builder.HasKey(address => address.DeliveryAddressId);

        builder.Property(address => address.OrderId)
            .IsRequired();

        builder.Property(address => address.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(address => address.ZipCode)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(address => address.Street)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(address => address.Number)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(address => address.Complement)
            .HasMaxLength(100);

        builder.Property(address => address.Neighborhood)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(address => address.City)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(address => address.State)
            .IsRequired()
            .HasMaxLength(2);

        builder.HasIndex(address => address.OrderId)
            .IsUnique();
    }
}
