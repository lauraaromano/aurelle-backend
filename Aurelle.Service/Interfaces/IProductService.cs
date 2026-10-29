using Aurelle.Model.DTOs.Products;
using Aurelle.Model.Entities;

namespace Aurelle.Service.Interfaces;

public interface IProductService
{
    Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<Product?> GetByIdAsync(
        int productId,
        CancellationToken cancellationToken = default
    );

    Task<Product> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default
    );

    Task<Product?> UpdateAsync(
        int productId,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default
    );

    Task<bool> DeleteAsync(
        int productId,
        CancellationToken cancellationToken = default
    );
}
