using FluentValidation;
using DreamLanka.Application.DTOs.Product;

namespace DreamLanka.Application.Validators.Product;

public class CreateProductValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name is required")
            .MaximumLength(200).WithMessage("Product name must not exceed 200 characters");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Product description is required")
            .MaximumLength(1000).WithMessage("Product description must not exceed 1000 characters");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Stock quantity cannot be negative");

        RuleFor(x => x.Unit)
            .NotEmpty().WithMessage("Unit is required")
            .MaximumLength(20).WithMessage("Unit must not exceed 20 characters");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Category is required");

        RuleFor(x => x.DiscountPercentage)
            .InclusiveBetween(0, 100).When(x => x.DiscountPercentage.HasValue)
            .WithMessage("Discount percentage must be between 0 and 100");

        RuleFor(x => x.Images)
            .Must(images => images != null && images.Count > 0).WithMessage("At least one product image is required")
            .Must(images => images != null && images.Count <= 5).WithMessage("Maximum 5 images allowed");
    }
}


