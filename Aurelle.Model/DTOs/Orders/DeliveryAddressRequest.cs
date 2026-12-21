using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aurelle.Model.DTOs.Orders;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public class DeliveryAddressRequest
{
    [Required(ErrorMessage = "O nome completo é obrigatório.")]
    [StringLength(150, ErrorMessage = "O nome deve ter até 150 caracteres.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "O CEP é obrigatório.")]
    [StringLength(20, ErrorMessage = "O CEP deve ter até 20 caracteres.")]
    public string ZipCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "A rua é obrigatória.")]
    [StringLength(200, ErrorMessage = "A rua deve ter até 200 caracteres.")]
    public string Street { get; set; } = string.Empty;

    [Required(ErrorMessage = "O número é obrigatório.")]
    [StringLength(20, ErrorMessage = "O número deve ter até 20 caracteres.")]
    public string Number { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "O complemento deve ter até 100 caracteres.")]
    public string? Complement { get; set; }

    [Required(ErrorMessage = "O bairro é obrigatório.")]
    [StringLength(100, ErrorMessage = "O bairro deve ter até 100 caracteres.")]
    public string Neighborhood { get; set; } = string.Empty;

    [Required(ErrorMessage = "A cidade é obrigatória.")]
    [StringLength(100, ErrorMessage = "A cidade deve ter até 100 caracteres.")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "O estado deve conter a sigla com duas letras.")]
    [StringLength(
        2,
        MinimumLength = 2,
        ErrorMessage = "O estado deve conter exatamente duas letras."
    )]
    public string State { get; set; } = string.Empty;
}
