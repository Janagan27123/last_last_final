using DreamLanka.Domain.Enums;

namespace DreamLanka.Domain.Entities;

public class Notification : BaseEntity
{
    public Guid UserId { get; set; }
    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; } = false;
    public DateTime? ReadAt { get; set; }
    public string? RelatedEntityId { get; set; } // OrderId, etc.

    // Navigation properties
    public virtual User User { get; set; } = null!;
}


