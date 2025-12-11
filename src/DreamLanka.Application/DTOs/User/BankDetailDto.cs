namespace DreamLanka.Application.DTOs.User;

public class BankDetailDto
{
    public string BankName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountHolderName { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string? SwiftCode { get; set; }
}


