using Aurelle.Model.DTOs.Products;
using Aurelle.Model.Entities;
using Aurelle.Repository.Interfaces;
using Aurelle.Service.Interfaces;

namespace Aurelle.Service;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default
    )
    {
        return await _productRepository.GetAllAsync(
            cancellationToken
        );
    }

    public async Task<Product?> GetByIdAsync(
        int productId,
        CancellationToken cancellationToken = default
    )
    {
        if (productId <= 0)
        {
            return null;
        }

        return await _productRepository.GetByIdAsync(
            productId,
            cancellationToken
        );
    }

    public async Task<Product> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var product = new Product
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            ImageUrl = request.ImageUrl?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        };

        return await _productRepository.AddAsync(
            product,
            cancellationToken
        );
    }

    public async Task<Product?> UpdateAsync(
        int productId,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default
    )
    {
        if (productId <= 0)
        {
            return null;
        }

        var product = await _productRepository.GetByIdAsync(
            productId,
            cancellationToken
        );

        if (product is null)
        {
            return null;
        }

        product.Name = request.Name.Trim();
        product.Description = request.Description?.Trim();
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;
        product.ImageUrl = request.ImageUrl?.Trim();

        return await _productRepository.UpdateAsync(
            product,
            cancellationToken
        );
    }

    public async Task<bool> DeleteAsync(
        int productId,
        CancellationToken cancellationToken = default
    )
    {
        if (productId <= 0)
        {
            return false;
        }

        var product = await _productRepository.GetByIdAsync(
            productId,
            cancellationToken
        );

        if (product is null)
        {
            return false;
        }

        return await _productRepository.DeleteAsync(
            product,
            cancellationToken
        );
    }
}
