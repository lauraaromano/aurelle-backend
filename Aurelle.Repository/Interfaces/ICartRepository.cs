using Aurelle.Model.Entities;

namespace Aurelle.Repository.Interfaces;

public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(
        int userId,
        CancellationToken cancellationToken = default
    );

    Task<CartItem?> GetItemByUserIdAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default
    );

    Task<Cart> AddAsync(
        Cart cart,
        CancellationToken cancellationToken = default
    );

    Task<Cart> UpdateAsync(
        Cart cart,
        CancellationToken cancellationToken = default
    );

    Task ClearAsync(
        Cart cart,
        CancellationToken cancellationToken = default
    );
}