using Aurelle.Data.Context;
using Aurelle.Model.Entities;
using Aurelle.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aurelle.Repository;

public class OrderRepository : IOrderRepository
{
    private readonly AurelleDbContext _context;

    public OrderRepository(AurelleDbContext context)
    {
        _context = context;
    }

    public async Task<Order> AddAsync(
        Order order,
        CancellationToken cancellationToken = default
    )
    {
        await _context.Orders.AddAsync(order, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return order;
    }

    public async Task<IReadOnlyList<Order>> GetByUserIdAsync(
        int userId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(order => order.OrderItems)
            .Include(order => order.DeliveryAddress)
            .Where(order => order.UserId == userId)
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Order?> GetByIdAndUserIdAsync(
        int orderId,
        int userId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(order => order.OrderItems)
            .Include(order => order.DeliveryAddress)
            .FirstOrDefaultAsync(
                order =>
                    order.OrderId == orderId &&
                    order.UserId == userId,
                cancellationToken
            );
    }
}
