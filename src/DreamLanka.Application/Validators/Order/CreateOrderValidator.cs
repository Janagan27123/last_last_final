using FluentValidation;
using DreamLanka.Application.DTOs.Order;

namespace DreamLanka.Application.Validators.Order;

public class CreateOrderValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.VendorId)
            .NotEmpty().WithMessage("Vendor is required");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Order must contain at least one item")
            .Must(items => items != null && items.All(item => item.Quantity > 0))
            .WithMessage("All items must have quantity greater than 0");

        RuleFor(x => x.DeliveryAddress)
            .NotEmpty().WithMessage("Delivery address is required")
            .MaximumLength(500).WithMessage("Delivery address must not exceed 500 characters");

        RuleFor(x => x.ScheduledDeliveryDate)
            .GreaterThan(DateTime.UtcNow).When(x => x.ScheduledDeliveryDate.HasValue)
            .WithMessage("Scheduled delivery date must be in the future");
    }
}


