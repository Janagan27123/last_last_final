using DreamLanka.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace DreamLanka.Application.DTOs.Delivery;

public class UpdateDeliveryStatusDto
{
    public Guid OrderId { get; set; }
    public OrderStatus Status { get; set; }
    public string? Notes { get; set; }
    public IFormFile? DeliveryPhoto { get; set; }
}

