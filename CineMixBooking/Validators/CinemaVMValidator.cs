using CineMixBooking.ViewModels.Admin;
using FluentValidation;

namespace CineMixBooking.Validators;

public class CinemaVMValidator : AbstractValidator<CinemaVM>
{
    public CinemaVMValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Cinema name is required.")
            .MaximumLength(150).WithMessage("Cinema name cannot exceed 150 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.Address)
            .MaximumLength(250).WithMessage("Address cannot exceed 250 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Address));

        RuleFor(x => x.ImageFile)
            .NotNull().WithMessage("Cinema image is required.")
            .When(x => x.Id == 0);

        RuleFor(x => x.ImageFile)
            .MustBeValidImage();
    }
}
