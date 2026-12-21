namespace Aurelle.Model.DTOs.Orders;

public class OrderResponse
{
    public int OrderId { get; set; }

    public decimal TotalAmount { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;

    public string PaymentStatus { get; set; } = string.Empty;

    public string OrderStatus { get; set; } = string.Empty;

    public IReadOnlyList<OrderItemResponse> Items { get; set; } =
        new List<OrderItemResponse>();

    public DeliveryAddressResponse Address { get; set; } = new();

    public DateTime CreatedAt { get; set; }
}

public class DeliveryAddressResponse
{
    public string FullName { get; set; } = string.Empty;

    public string ZipCode { get; set; } = string.Empty;

    public string Street { get; set; } = string.Empty;

    public string Number { get; set; } = string.Empty;

    public string? Complement { get; set; }

    public string Neighborhood { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;
}
