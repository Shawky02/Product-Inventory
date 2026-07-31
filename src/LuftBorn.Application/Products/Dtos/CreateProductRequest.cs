using System.ComponentModel.DataAnnotations;

namespace LuftBorn.Application.Products.Dtos;

public class CreateProductRequest
{
    [Required]
    [StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(80, MinimumLength = 2)]
    public string Category { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Stock quantity must be at least 1 for a new product.")]
    public int StockQuantity { get; set; }
}
