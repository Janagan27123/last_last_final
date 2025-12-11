using DreamLanka.Domain.Enums;

namespace DreamLanka.Domain.Entities;

public class OTPRequest : BaseEntity
{
    public Guid UserId { get; set; }
    public string OTPCode { get; set; } = string.Empty;
    public OTPType Type { get; set; }
    public string ContactInfo { get; set; } = string.Empty; // Email or Phone
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; } = false;
    public DateTime? UsedAt { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
}


