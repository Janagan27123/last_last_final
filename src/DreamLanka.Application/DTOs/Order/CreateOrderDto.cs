using DreamLanka.Domain.Enums;

namespace DreamLanka.Application.DTOs.Order;

public class CreateOrderDto
{
    public Guid VendorId { get; set; }
    public List<OrderItemCreateDto> Items { get; set; } = new();
    public PaymentMethod PaymentMethod { get; set; }
    public DateTime? ScheduledDeliveryDate { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public string? DeliveryNotes { get; set; }
    public bool IsBulkOrder { get; set; } = false;
    public string? PromotionCode { get; set; }
}


