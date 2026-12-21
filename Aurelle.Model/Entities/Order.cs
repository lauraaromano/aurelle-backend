namespace Aurelle.Model.Entities;

public class Order
{
    public int OrderId { get; set; }

    public int UserId { get; set; }

    public decimal TotalAmount { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;

    public string PaymentStatus { get; set; } = string.Empty;

    public string OrderStatus { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; } =
        new List<OrderItem>();

    public DeliveryAddress DeliveryAddress { get; set; } = null!;
}
