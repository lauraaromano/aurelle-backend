using Aurelle.Model.DTOs.Orders;

namespace Aurelle.Service.Interfaces;

public interface IOrderService
{
    Task<OrderResponse> CreateAsync(
        int userId,
        CreateOrderRequest request,
        CancellationToken cancellationToken = default
    );

    Task<IReadOnlyList<OrderResponse>> GetByUserIdAsync(
        int userId,
        CancellationToken cancellationToken = default
    );

    Task<OrderResponse?> GetByIdAsync(
        int orderId,
        int userId,
        CancellationToken cancellationToken = default
    );
}
