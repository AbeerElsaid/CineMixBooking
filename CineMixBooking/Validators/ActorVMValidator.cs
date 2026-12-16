using CineMixBooking.ViewModels.Admin;
using FluentValidation;

namespace CineMixBooking.Validators;

public class ActorVMValidator : AbstractValidator<ActorVM>
{
    public ActorVMValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100);

        RuleFor(x => x.Bio)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrWhiteSpace(x.Bio));

        RuleFor(x => x.News)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrWhiteSpace(x.News));

        RuleFor(x => x.ImageFile)
            .NotNull().WithMessage("Actor image is required.")
            .When(x => x.Id == 0);

        RuleFor(x => x.ImageFile)
            .MustBeValidImage();
    }
}
