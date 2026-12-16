using System.ComponentModel.DataAnnotations;

namespace CineMixBooking.ViewModels.Admin;

public class ActorVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "First name is required.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    public string LastName { get; set; } = string.Empty;

    public string? Bio { get; set; }

    public string? News { get; set; }

    public string? ExistingImg { get; set; }
    public IFormFile? ImageFile { get; set; }
}