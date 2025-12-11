using DreamLanka.Domain.Enums;

namespace DreamLanka.Domain.Entities;

public class Payment : BaseEntity
{
    public Guid OrderId { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime? PaidAt { get; set; }
    public string? PaymentGatewayResponse { get; set; } // JSON response from payment gateway

    // Navigation properties
    public virtual Order Order { get; set; } = null!;
}


