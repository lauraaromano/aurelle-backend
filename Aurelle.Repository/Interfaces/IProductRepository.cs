using Aurelle.Model.Entities;

namespace Aurelle.Repository.Interfaces;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<Product?> GetByIdAsync(
        int productId,
        CancellationToken cancellationToken = default
    );

    Task<bool> TryDecreaseStockAsync(
        int productId,
        int quantity,
        CancellationToken cancellationToken = default
    );

    Task<Product> AddAsync(
        Product product,
        CancellationToken cancellationToken = default
    );

    Task<Product> UpdateAsync(
        Product product,
        CancellationToken cancellationToken = default
    );

    Task<bool> DeleteAsync(
        Product product,
        CancellationToken cancellationToken = default
    );
}
