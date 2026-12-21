using Aurelle.Data.Context;
using Aurelle.Model.DTOs.Orders;
using Aurelle.Model.Entities;
using Aurelle.Repository.Interfaces;
using Aurelle.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aurelle.Service;

public class OrderService : IOrderService
{
    private const string ApprovedPaymentStatus = "Approved";
    private const string ReceivedOrderStatus = "Received";

    private readonly AurelleDbContext _context;
    private readonly ICartRepository _cartRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;

    public OrderService(
        AurelleDbContext context,
        ICartRepository cartRepository,
        IOrderRepository orderRepository,
        IProductRepository productRepository
    )
    {
        _context = context;
        _cartRepository = cartRepository;
        _orderRepository = orderRepository;
        _productRepository = productRepository;
    }

    public async Task<OrderResponse> CreateAsync(
        int userId,
        CreateOrderRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var paymentMethod = ValidateRequest(request);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken
            );

        var cart = await _cartRepository.GetByUserIdAsync(
            userId,
            cancellationToken
        );

        if (cart is null || cart.Items.Count == 0)
        {
            throw new InvalidOperationException(
                "Não é possível finalizar um carrinho vazio."
            );
        }

        foreach (var item in cart.Items)
        {
            if (!item.Product.IsActive)
            {
                throw new InvalidOperationException(
                    $"O produto '{item.Product.Name}' está inativo."
                );
            }

            if (item.Quantity <= 0 ||
                item.Quantity > item.Product.StockQuantity)
            {
                throw new InvalidOperationException(
                    $"Estoque insuficiente para o produto " +
                    $"'{item.Product.Name}'."
                );
            }
        }

        var order = new Order
        {
            UserId = userId,
            TotalAmount = cart.Items.Sum(
                item => item.Product.Price * item.Quantity
            ),
            PaymentMethod = paymentMethod,
            PaymentStatus = ApprovedPaymentStatus,
            OrderStatus = ReceivedOrderStatus,
            CreatedAt = DateTime.UtcNow,
            OrderItems = cart.Items
                .Select(item => new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    UnitPrice = item.Product.Price,
                    Quantity = item.Quantity,
                    TotalPrice = item.Product.Price * item.Quantity,
                    ImageUrl = item.Product.ImageUrl,
                })
                .ToList(),
            DeliveryAddress = MapAddress(request.Address),
        };

        foreach (var item in cart.Items)
        {
            var stockUpdated =
                await _productRepository.TryDecreaseStockAsync(
                    item.ProductId,
                    item.Quantity,
                    cancellationToken
                );

            if (!stockUpdated)
            {
                throw new InvalidOperationException(
                    $"Estoque insuficiente para o produto " +
                    $"'{item.Product.Name}'. Atualize o carrinho."
                );
            }
        }

        await _orderRepository.AddAsync(order, cancellationToken);
        await _cartRepository.ClearAsync(cart, cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return MapToResponse(order);
    }

    public async Task<IReadOnlyList<OrderResponse>> GetByUserIdAsync(
        int userId,
        CancellationToken cancellationToken = default
    )
    {
        var orders = await _orderRepository.GetByUserIdAsync(
            userId,
            cancellationToken
        );

        return orders.Select(MapToResponse).ToList();
    }

    public async Task<OrderResponse?> GetByIdAsync(
        int orderId,
        int userId,
        CancellationToken cancellationToken = default
    )
    {
        if (orderId <= 0)
        {
            return null;
        }

        var order = await _orderRepository.GetByIdAndUserIdAsync(
            orderId,
            userId,
            cancellationToken
        );

        return order is null ? null : MapToResponse(order);
    }

    private static string ValidateRequest(CreateOrderRequest request)
    {
        if (request is null)
        {
            throw new InvalidOperationException(
                "Os dados do pedido são obrigatórios."
            );
        }

        if (request.PaymentMethod is not ("Pix" or "Card"))
        {
            throw new InvalidOperationException(
                "A forma de pagamento deve ser Pix ou Card."
            );
        }

        var address = request.Address;

        if (address is null ||
            string.IsNullOrWhiteSpace(address.FullName) ||
            string.IsNullOrWhiteSpace(address.ZipCode) ||
            string.IsNullOrWhiteSpace(address.Street) ||
            string.IsNullOrWhiteSpace(address.Number) ||
            string.IsNullOrWhiteSpace(address.Neighborhood) ||
            string.IsNullOrWhiteSpace(address.City) ||
            string.IsNullOrWhiteSpace(address.State))
        {
            throw new InvalidOperationException(
                "Preencha todos os campos obrigatórios do endereço."
            );
        }

        if (address.FullName.Length > 150 ||
            address.ZipCode.Length > 20 ||
            address.Street.Length > 200 ||
            address.Number.Length > 20 ||
            address.Complement?.Length > 100 ||
            address.Neighborhood.Length > 100 ||
            address.City.Length > 100 ||
            address.State.Trim().Length != 2)
        {
            throw new InvalidOperationException(
                "Um ou mais campos do endereço são inválidos."
            );
        }

        return request.PaymentMethod;
    }

    private static DeliveryAddress MapAddress(
        DeliveryAddressRequest address
    )
    {
        return new DeliveryAddress
        {
            FullName = address.FullName.Trim(),
            ZipCode = address.ZipCode.Trim(),
            Street = address.Street.Trim(),
            Number = address.Number.Trim(),
            Complement = string.IsNullOrWhiteSpace(address.Complement)
                ? null
                : address.Complement.Trim(),
            Neighborhood = address.Neighborhood.Trim(),
            City = address.City.Trim(),
            State = address.State.Trim().ToUpperInvariant(),
        };
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            OrderId = order.OrderId,
            TotalAmount = order.TotalAmount,
            PaymentMethod = order.PaymentMethod,
            PaymentStatus = order.PaymentStatus,
            OrderStatus = order.OrderStatus,
            Items = order.OrderItems
                .Select(item => new OrderItemResponse
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    TotalPrice = item.TotalPrice,
                    ImageUrl = item.ImageUrl,
                })
                .ToList(),
            Address = new DeliveryAddressResponse
            {
                FullName = order.DeliveryAddress.FullName,
                ZipCode = order.DeliveryAddress.ZipCode,
                Street = order.DeliveryAddress.Street,
                Number = order.DeliveryAddress.Number,
                Complement = order.DeliveryAddress.Complement,
                Neighborhood = order.DeliveryAddress.Neighborhood,
                City = order.DeliveryAddress.City,
                State = order.DeliveryAddress.State,
            },
            CreatedAt = order.CreatedAt,
        };
    }
}
