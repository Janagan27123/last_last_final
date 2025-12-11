using DreamLanka.Domain.Enums;

namespace DreamLanka.Application.DTOs.Order;

public class OrderDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Guid? VendorId { get; set; }
    public string? VendorName { get; set; }
    public Guid? DeliveryPartnerId { get; set; }
    public string? DeliveryPartnerName { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal? DeliveryFee { get; set; }
    public decimal? DiscountAmount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus? PaymentStatus { get; set; }
    public DateTime? ScheduledDeliveryDate { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public string? DeliveryNotes { get; set; }
    public bool IsBulkOrder { get; set; }
    public List<OrderItemDto> OrderItems { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}


