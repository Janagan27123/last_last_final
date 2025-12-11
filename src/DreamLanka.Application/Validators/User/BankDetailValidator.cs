using FluentValidation;
using DreamLanka.Application.DTOs.User;

namespace DreamLanka.Application.Validators.User;

public class BankDetailValidator : AbstractValidator<BankDetailDto>
{
    public BankDetailValidator()
    {
        RuleFor(x => x.BankName)
            .NotEmpty().WithMessage("Bank name is required")
            .MaximumLength(100).WithMessage("Bank name must not exceed 100 characters");

        RuleFor(x => x.AccountNumber)
            .NotEmpty().WithMessage("Account number is required")
            .MaximumLength(50).WithMessage("Account number must not exceed 50 characters");

        RuleFor(x => x.AccountHolderName)
            .NotEmpty().WithMessage("Account holder name is required")
            .MaximumLength(100).WithMessage("Account holder name must not exceed 100 characters");

        RuleFor(x => x.BranchName)
            .NotEmpty().WithMessage("Branch name is required")
            .MaximumLength(100).WithMessage("Branch name must not exceed 100 characters");
    }
}


