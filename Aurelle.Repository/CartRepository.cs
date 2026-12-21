using Aurelle.Data.Context;
using Aurelle.Model.Entities;
using Aurelle.Repository.Interfaces;

using Microsoft.EntityFrameworkCore;

namespace Aurelle.Repository;

public class CartRepository : ICartRepository
{
    private readonly AurelleDbContext _context;

    public CartRepository(AurelleDbContext context)
    {
        _context = context;
    }

    public async Task<Cart?> GetByUserIdAsync(
        int userId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.Carts
            .Include(cart => cart.Items)
            .ThenInclude(item => item.Product)
            .FirstOrDefaultAsync(
                cart => cart.UserId == userId,
                cancellationToken
            );
    }

    public async Task<CartItem?> GetItemByUserIdAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.CartItems
            .Include(item => item.Product)
            .Include(item => item.Cart)
            .FirstOrDefaultAsync(
                item =>
                    item.Cart.UserId == userId &&
                    item.ProductId == productId,
                cancellationToken
            );
    }

    public async Task<Cart> AddAsync(
        Cart cart,
        CancellationToken cancellationToken = default
    )
    {
        await _context.Carts.AddAsync(
            cart,
            cancellationToken
        );

        await _context.SaveChangesAsync(
            cancellationToken
        );

        return cart;
    }

    public async Task<Cart> UpdateAsync(
        Cart cart,
        CancellationToken cancellationToken = default
    )
    {
        cart.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(
            cancellationToken
        );

        return cart;
    }

    public async Task ClearAsync(
        Cart cart,
        CancellationToken cancellationToken = default
    )
    {
        _context.CartItems.RemoveRange(cart.Items);

        cart.Items.Clear();
        cart.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(
            cancellationToken
        );
    }
}