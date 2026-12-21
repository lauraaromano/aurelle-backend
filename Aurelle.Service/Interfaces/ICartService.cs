using Aurelle.Model.DTOs.Cart;

namespace Aurelle.Service.Interfaces;

public interface ICartService
{
    Task<CartResponse> GetAsync(
        int userId,
        CancellationToken cancellationToken = default
    );

    Task<CartItemResponse?> GetItemAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default
    );

    Task<CartResponse> AddItemAsync(
        int userId,
        AddCartItemRequest request,
        CancellationToken cancellationToken = default
    );

    Task<CartResponse?> UpdateItemAsync(
        int userId,
        int productId,
        UpdateCartItemRequest request,
        CancellationToken cancellationToken = default
    );

    Task<bool> RemoveItemAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default
    );

    Task ClearAsync(
        int userId,
        CancellationToken cancellationToken = default
    );
}