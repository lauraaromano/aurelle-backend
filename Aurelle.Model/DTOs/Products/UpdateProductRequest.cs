using System.ComponentModel.DataAnnotations;

namespace Aurelle.Model.DTOs.Products;

public class UpdateProductRequest
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(0.01, 99999999.99)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    [Url]
    [StringLength(500)]
    public string? ImageUrl { get; set; }
}
