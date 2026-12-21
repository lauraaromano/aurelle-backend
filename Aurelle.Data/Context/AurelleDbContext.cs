using Aurelle.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurelle.Data.Context;

public class AurelleDbContext : DbContext
{
    public AurelleDbContext(
        DbContextOptions<AurelleDbContext> options
    )
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    public DbSet<User> Users => Set<User>();

    public DbSet<Cart> Carts => Set<Cart>();

    public DbSet<CartItem> CartItems => Set<CartItem>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder
    )
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AurelleDbContext).Assembly
        );
    }
}