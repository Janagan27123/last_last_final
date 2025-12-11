namespace DreamLanka.Domain.Entities;

public class Rating : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid ProductId { get; set; }
    public Guid OrderId { get; set; }
    public int RatingValue { get; set; } // 1-5

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
    public virtual Order Order { get; set; } = null!;
}


