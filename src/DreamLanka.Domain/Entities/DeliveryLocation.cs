namespace DreamLanka.Domain.Entities;

public class DeliveryLocation : BaseEntity
{
    public Guid OrderId { get; set; }
    public Guid DeliveryPartnerId { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual Order Order { get; set; } = null!;
    public virtual User DeliveryPartner { get; set; } = null!;
}


