using Aurelle.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aurelle.Data.Configurations;

public class OrderItemConfiguration
    : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");

        builder.HasKey(item => item.OrderItemId);

        builder.Property(item => item.OrderId)
            .IsRequired();

        builder.Property(item => item.ProductId)
            .IsRequired();

        builder.Property(item => item.ProductName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(item => item.UnitPrice)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(item => item.Quantity)
            .IsRequired();

        builder.Property(item => item.TotalPrice)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(item => item.ImageUrl)
            .HasMaxLength(500);

        builder.HasIndex(item => item.ProductId);

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
