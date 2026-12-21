using Aurelle.Model.DTOs.Cart;
using Aurelle.Model.Entities;
using Aurelle.Repository.Interfaces;
using Aurelle.Service.Interfaces;

namespace Aurelle.Service;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public CartService(
        ICartRepository cartRepository,
        IProductRepository productRepository
    )
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<CartResponse> GetAsync(
        int userId,
        CancellationToken cancellationToken = default
    )
    {
        var cart = await _cartRepository.GetByUserIdAsync(
            userId,
            cancellationToken
        );

        return cart is null
            ? CreateEmptyCartResponse(userId)
            : MapToResponse(cart);
    }

    public async Task<CartItemResponse?> GetItemAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default
    )
    {
        if (productId <= 0)
        {
            return null;
        }

        var item = await _cartRepository.GetItemByUserIdAsync(
            userId,
            productId,
            cancellationToken
        );

        return item is null
            ? null
            : MapItemToResponse(item);
    }

    public async Task<CartResponse> AddItemAsync(
        int userId,
        AddCartItemRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var product = await _productRepository.GetByIdAsync(
            request.ProductId,
            cancellationToken
        );

        if (product is null || !product.IsActive)
        {
            throw new InvalidOperationException(
                "Produto não encontrado ou inativo."
            );
        }

        if (request.Quantity <= 0)
        {
            throw new InvalidOperationException(
                "A quantidade deve ser maior que zero."
            );
        }

        var cart = await _cartRepository.GetByUserIdAsync(
            userId,
            cancellationToken
        );

        if (cart is null)
        {
            ValidateStock(
                product,
                request.Quantity
            );

            cart = new Cart
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            cart.Items.Add(new CartItem
            {
                CartId = cart.CartId,
                ProductId = product.ProductId,
                Quantity = request.Quantity,
            });

            await _cartRepository.AddAsync(
                cart,
                cancellationToken
            );

            var createdCart =
                await _cartRepository.GetByUserIdAsync(
                    userId,
                    cancellationToken
                );

            return MapToResponse(createdCart!);
        }

        var existingItem = cart.Items.FirstOrDefault(
            item => item.ProductId == product.ProductId
        );

        if (existingItem is null)
        {
            ValidateStock(
                product,
                request.Quantity
            );

            cart.Items.Add(new CartItem
            {
                CartId = cart.CartId,
                ProductId = product.ProductId,
                Product = product,
                Quantity = request.Quantity,
            });
        }
        else
        {
            var newQuantity =
                existingItem.Quantity + request.Quantity;

            ValidateStock(product, newQuantity);

            existingItem.Quantity = newQuantity;
        }

        cart.UpdatedAt = DateTime.UtcNow;

        await _cartRepository.UpdateAsync(
            cart,
            cancellationToken
        );

        var refreshedCart =
            await _cartRepository.GetByUserIdAsync(
                userId,
                cancellationToken
            );

        return MapToResponse(refreshedCart!);
    }

    public async Task<CartResponse?> UpdateItemAsync(
        int userId,
        int productId,
        UpdateCartItemRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var cart = await _cartRepository.GetByUserIdAsync(
            userId,
            cancellationToken
        );

        if (cart is null)
        {
            return null;
        }

        var item = cart.Items.FirstOrDefault(
            currentItem =>
                currentItem.ProductId == productId
        );

        if (item is null)
        {
            return null;
        }

        if (request.Quantity <= 0)
        {
            throw new InvalidOperationException(
                "A quantidade deve ser maior que zero."
            );
        }

        ValidateStock(
            item.Product,
            request.Quantity
        );

        item.Quantity = request.Quantity;
        cart.UpdatedAt = DateTime.UtcNow;

        var updatedCart = await _cartRepository.UpdateAsync(
            cart,
            cancellationToken
        );

        return MapToResponse(updatedCart);
    }

    public async Task<bool> RemoveItemAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default
    )
    {
        var cart = await _cartRepository.GetByUserIdAsync(
            userId,
            cancellationToken
        );

        if (cart is null)
        {
            return false;
        }

        var item = cart.Items.FirstOrDefault(
            currentItem =>
                currentItem.ProductId == productId
        );

        if (item is null)
        {
            return false;
        }

        cart.Items.Remove(item);
        cart.UpdatedAt = DateTime.UtcNow;

        await _cartRepository.UpdateAsync(
            cart,
            cancellationToken
        );

        return true;
    }

    public async Task ClearAsync(
        int userId,
        CancellationToken cancellationToken = default
    )
    {
        var cart = await _cartRepository.GetByUserIdAsync(
            userId,
            cancellationToken
        );

        if (cart is null)
        {
            return;
        }

        await _cartRepository.ClearAsync(
            cart,
            cancellationToken
        );
    }

    private static void ValidateStock(
        Product product,
        int quantity
    )
    {
        if (quantity > product.StockQuantity)
        {
            throw new InvalidOperationException(
                $"Quantidade indisponível para o produto " +
                $"'{product.Name}'."
            );
        }
    }

    private static CartResponse CreateEmptyCartResponse(
        int userId
    )
    {
        return new CartResponse
        {
            CartId = 0,
            UserId = userId,
            Items = new List<CartItemResponse>(),
            Total = 0,
        };
    }

    private static CartResponse MapToResponse(
        Cart cart
    )
    {
        var items = cart.Items
            .Select(MapItemToResponse)
            .ToList();

        return new CartResponse
        {
            CartId = cart.CartId,
            UserId = cart.UserId,
            Items = items,
            Total = items.Sum(
                item => item.TotalPrice
            ),
        };
    }

    private static CartItemResponse MapItemToResponse(
        CartItem item
    )
    {
        return new CartItemResponse
        {
            ProductId = item.ProductId,
            ProductName = item.Product.Name,
            Description = item.Product.Description,
            UnitPrice = item.Product.Price,
            Quantity = item.Quantity,
            ImageUrl = item.Product.ImageUrl,
            TotalPrice =
                item.Product.Price * item.Quantity,
        };
    }
}