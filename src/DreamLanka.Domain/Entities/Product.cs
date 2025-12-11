namespace DreamLanka.Domain.Entities;

public class Product : BaseEntity
{
    public Guid VendorId { get; set; }
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string Unit { get; set; } = string.Empty; // kg, piece, dozen, etc.
    public bool IsActive { get; set; } = true;
    public bool IsPremium { get; set; } = false; // For premium subscription priority listing
    public int ViewCount { get; set; } = 0;
    public decimal? DiscountPercentage { get; set; }

    // Navigation properties
    public virtual User Vendor { get; set; } = null!;
    public virtual ProductCategory Category { get; set; } = null!;
    public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();
}


