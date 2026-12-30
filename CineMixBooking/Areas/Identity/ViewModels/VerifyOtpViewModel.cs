using System.ComponentModel.DataAnnotations;

namespace CineMixBooking.Areas.Identity.ViewModels;

public class VerifyOtpViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter the 6-digit OTP code.")]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be 6 digits.")]
    [Display(Name = "OTP Code")]
    public string OtpCode { get; set; } = string.Empty;
}