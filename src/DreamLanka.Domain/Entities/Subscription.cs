using DreamLanka.Domain.Enums;

namespace DreamLanka.Domain.Entities;

public class Subscription : BaseEntity
{
    public Guid UserId { get; set; }
    public SubscriptionPlan Plan { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; } = true;
    public decimal? AmountPaid { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
}


