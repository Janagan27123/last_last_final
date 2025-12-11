namespace DreamLanka.Domain.Entities;

public class BankDetail : BaseEntity
{
    public Guid UserId { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountHolderName { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string? SwiftCode { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
}


