namespace DreamLanka.Domain.Entities;

public class Payout : BaseEntity
{
    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PayoutDate { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Processed, Failed
    public string? TransactionReference { get; set; }
    public string? Notes { get; set; }
    public DateTime StartDate { get; set; } // Period start
    public DateTime EndDate { get; set; } // Period end

    // Navigation properties
    public virtual User User { get; set; } = null!;
}


