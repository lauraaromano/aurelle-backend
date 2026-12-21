using Aurelle.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aurelle.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(order => order.OrderId);

        builder.Property(order => order.UserId)
            .IsRequired();

        builder.Property(order => order.TotalAmount)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(order => order.PaymentMethod)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(order => order.PaymentStatus)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(order => order.OrderStatus)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(order => order.CreatedAt)
            .IsRequired();

        builder.HasIndex(order => new
        {
            order.UserId,
            order.CreatedAt,
        });

        builder.HasOne(order => order.User)
            .WithMany()
            .HasForeignKey(order => order.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(order => order.OrderItems)
            .WithOne(item => item.Order)
            .HasForeignKey(item => item.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(order => order.DeliveryAddress)
            .WithOne(address => address.Order)
            .HasForeignKey<DeliveryAddress>(address => address.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
