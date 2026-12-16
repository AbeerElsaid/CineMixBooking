using CineMixBooking.ViewModels.Admin;
using FluentValidation;

namespace CineMixBooking.Validators;

public class CategoryVMValidator : AbstractValidator<CategoryVM>
{
    public CategoryVMValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Category name is required.")
            .MinimumLength(2).WithMessage("Category name must be at least 2 characters.")
            .MaximumLength(100).WithMessage("Category name cannot exceed 100 characters.");
    }
}