using DreamLanka.Application.DTOs.Order;
using DreamLanka.Domain.Enums;

namespace DreamLanka.Application.DTOs.Delivery;

public class DeliveryJobDto
{
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime? ScheduledDeliveryDate { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}

