using Microsoft.AspNetCore.Http;
using FluentValidation;

namespace CineMixBooking.Validators;

public static class ValidationExtensions
{
    public static IRuleBuilderOptions<T, IFormFile?> MustBeValidImage<T>(this IRuleBuilder<T, IFormFile?> ruleBuilder)
    {
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

        return ruleBuilder
            .Must(file => file == null || allowedExtensions.Contains(Path.GetExtension(file.FileName).ToLowerInvariant()))
                .WithMessage("Only .jpg, .jpeg, .png, and .webp images are allowed.")
            .Must(file => file == null || file.Length <= 5 * 1024 * 1024)
                .WithMessage("Image size cannot exceed 5 MB.");
    }
}