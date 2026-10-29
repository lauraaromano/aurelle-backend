using Aurelle.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aurelle.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(product => product.ProductId);

        builder.Property(product => product.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(product => product.Description)
            .HasMaxLength(1000);

        builder.Property(product => product.Price)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(product => product.StockQuantity)
            .IsRequired();

        builder.Property(product => product.ImageUrl)
            .HasMaxLength(500);

        builder.Property(product => product.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(product => product.CreatedAt)
            .IsRequired();

        builder.HasIndex(product => product.IsActive);
    }
}
