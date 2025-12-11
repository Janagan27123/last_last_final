using DreamLanka.Domain.Enums;

namespace DreamLanka.Domain.Entities;

public class OrderTracking : BaseEntity
{
    public Guid OrderId { get; set; }
    public OrderStatus Status { get; set; }
    public string? Notes { get; set; }
    public string? Location { get; set; } // For delivery tracking

    // Navigation properties
    public virtual Order Order { get; set; } = null!;
}


