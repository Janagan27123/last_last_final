using Microsoft.AspNetCore.Http;

namespace DreamLanka.Application.DTOs.Product;

public class CreateProductDto
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal? DiscountPercentage { get; set; }
    public List<IFormFile> Images { get; set; } = new();
}

