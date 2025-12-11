namespace DreamLanka.Domain.Entities;

public class KYCDetail : BaseEntity
{
    public Guid UserId { get; set; }
    public string NICFrontPhotoUrl { get; set; } = string.Empty;
    public string NICBackPhotoUrl { get; set; } = string.Empty;
    public string SelfiePhotoUrl { get; set; } = string.Empty;
    public string AddressProofUrl { get; set; } = string.Empty;
    public string? AdminNotes { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public Guid? ReviewedBy { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
}


