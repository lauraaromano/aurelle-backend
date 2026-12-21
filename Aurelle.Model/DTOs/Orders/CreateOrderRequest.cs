using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aurelle.Model.DTOs.Orders;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public class CreateOrderRequest
{
    [Required(ErrorMessage = "A forma de pagamento é obrigatória.")]
    [RegularExpression(
        "^(Pix|Card)$",
        ErrorMessage = "A forma de pagamento deve ser Pix ou Card."
    )]
    public string PaymentMethod { get; set; } = string.Empty;

    [Required(ErrorMessage = "O endereço de entrega é obrigatório.")]
    public DeliveryAddressRequest Address { get; set; } = new();
}
