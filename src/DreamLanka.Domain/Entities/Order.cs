using DreamLanka.Domain.Enums;

namespace DreamLanka.Domain.Entities;

public class Order : BaseEntity
{
    public string OrderNumber { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public Guid? VendorId { get; set; }
    public Guid? DeliveryPartnerId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }
    public decimal? DeliveryFee { get; set; }
    public decimal? DiscountAmount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public DateTime? ScheduledDeliveryDate { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public string? DeliveryNotes { get; set; }
    public bool IsBulkOrder { get; set; } = false;
    public string? DeliveryCompletionPhotoUrl { get; set; }

    // Navigation properties
    public virtual User Customer { get; set; } = null!;
    public virtual User? Vendor { get; set; }
    public virtual User? DeliveryPartner { get; set; }
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public virtual ICollection<OrderTracking> OrderTrackings { get; set; } = new List<OrderTracking>();
    public virtual Payment? Payment { get; set; }
}


