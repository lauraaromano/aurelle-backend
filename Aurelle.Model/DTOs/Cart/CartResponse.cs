namespace Aurelle.Model.DTOs.Cart;

public class CartResponse
{
    public int CartId { get; set; }

    public int UserId { get; set; }

    public IReadOnlyList<CartItemResponse> Items { get; set; } =
        new List<CartItemResponse>();

    public decimal Total { get; set; }
}