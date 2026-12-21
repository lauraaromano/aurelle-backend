using Aurelle.Model.Entities;

namespace Aurelle.Repository.Interfaces;

public interface IOrderRepository
{
    Task<Order> AddAsync(
        Order order,
        CancellationToken cancellationToken = default
    );

    Task<IReadOnlyList<Order>> GetByUserIdAsync(
        int userId,
        CancellationToken cancellationToken = default
    );

    Task<Order?> GetByIdAndUserIdAsync(
        int orderId,
        int userId,
        CancellationToken cancellationToken = default
    );
}
