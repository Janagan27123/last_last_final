namespace DreamLanka.Application.DTOs.Rating;

public class CreateRatingDto
{
    public Guid ProductId { get; set; }
    public Guid OrderId { get; set; }
    public int RatingValue { get; set; }
    public string? Comment { get; set; }
}


