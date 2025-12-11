using DreamLanka.Domain.Enums;

namespace DreamLanka.Domain.Entities;

public class UserRoleMapping : BaseEntity
{
    public Guid UserId { get; set; }
    public UserRole Role { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
}


