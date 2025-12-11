namespace DreamLanka.Application.DTOs.Product;

public class UpdateProductDto
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public decimal? DiscountPercentage { get; set; }
}


