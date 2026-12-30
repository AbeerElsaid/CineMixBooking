using System.ComponentModel.DataAnnotations;

namespace CineMixBooking.Areas.Identity.ViewModels;

public class ProfileViewModel
{
    [Required(ErrorMessage = "First name is required.")]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "City")]
    public string? City { get; set; }

    [Display(Name = "Address")]
    public string? Address { get; set; }

    public bool EmailConfirmed { get; set; }

    public IList<string> Roles { get; set; } = new List<string>();
}