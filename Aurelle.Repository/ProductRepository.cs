using Aurelle.Data.Context;
using Aurelle.Model.Entities;
using Aurelle.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aurelle.Repository;

public class ProductRepository : IProductRepository
{
    private readonly AurelleDbContext _context;

    public ProductRepository(AurelleDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default
    )
    {
        return await _context.Products
            .AsNoTracking()
            .Where(product => product.IsActive)
            .OrderBy(product => product.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(
        int productId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(
                product =>
                    product.ProductId == productId &&
                    product.IsActive,
                cancellationToken
            );
    }

    public async Task<bool> TryDecreaseStockAsync(
        int productId,
        int quantity,
        CancellationToken cancellationToken = default
    )
    {
        var affectedRows = await _context.Products
            .Where(product =>
                product.ProductId == productId &&
                product.IsActive &&
                product.StockQuantity >= quantity)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    product => product.StockQuantity,
                    product => product.StockQuantity - quantity
                ),
                cancellationToken
            );

        return affectedRows == 1;
    }

    public async Task<Product> AddAsync(
        Product product,
        CancellationToken cancellationToken = default
    )
    {
        await _context.Products.AddAsync(
            product,
            cancellationToken
        );

        await _context.SaveChangesAsync(cancellationToken);

        return product;
    }

    public async Task<Product> UpdateAsync(
        Product product,
        CancellationToken cancellationToken = default
    )
    {
        _context.Products.Update(product);

        await _context.SaveChangesAsync(cancellationToken);

        return product;
    }

    public async Task<bool> DeleteAsync(
        Product product,
        CancellationToken cancellationToken = default
    )
    {
        product.IsActive = false;

        _context.Products.Update(product);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
