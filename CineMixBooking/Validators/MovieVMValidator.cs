using CineMixBooking.ViewModels.Admin;
using FluentValidation;

namespace CineMixBooking.Validators;

public class MovieVMValidator : AbstractValidator<MovieVM>
{
    public MovieVMValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Movie name is required.")
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Ticket price must be greater than 0.");

        RuleFor(x => x.DateTime)
            .NotEmpty().WithMessage("Show date and time is required.");

        RuleFor(x => x.CinemaId)
            .GreaterThan(0).WithMessage("Please select a cinema.");

        RuleFor(x => x.TrailerUrl)
            .MaximumLength(255)
            .When(x => !string.IsNullOrWhiteSpace(x.TrailerUrl));

        RuleFor(x => x.TrailerUrl)
            .Must(url => Uri.IsWellFormedUriString(url!, UriKind.Absolute))
            .WithMessage("Please enter a valid trailer URL.")
            .When(x => !string.IsNullOrWhiteSpace(x.TrailerUrl));

        RuleFor(x => x.MainImgFile)
            .NotNull().WithMessage("Main poster image is required.")
            .When(x => x.Id == 0 && string.IsNullOrWhiteSpace(x.ExistingMainImg));

        RuleFor(x => x.MainImgFile)
            .MustBeValidImage();

        When(x => x.SubImgFiles != null, () =>
        {
            RuleForEach(x => x.SubImgFiles).MustBeValidImage();
        });
    }
}
