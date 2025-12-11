namespace DreamLanka.Application.DTOs.Delivery;

public class DeliveryLocationDto
{
    public Guid OrderId { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public DateTime Timestamp { get; set; }
}


