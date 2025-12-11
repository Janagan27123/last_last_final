namespace DreamLanka.Application.DTOs.Admin;

public class KYCReviewDto
{
    public Guid UserId { get; set; }
    public bool IsApproved { get; set; }
    public string? AdminNotes { get; set; }
}


