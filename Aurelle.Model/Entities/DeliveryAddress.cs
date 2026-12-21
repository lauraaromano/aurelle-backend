namespace Aurelle.Model.Entities;

public class DeliveryAddress
{
    public int DeliveryAddressId { get; set; }

    public int OrderId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string ZipCode { get; set; } = string.Empty;

    public string Street { get; set; } = string.Empty;

    public string Number { get; set; } = string.Empty;

    public string? Complement { get; set; }

    public string Neighborhood { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;

    public Order Order { get; set; } = null!;
}
