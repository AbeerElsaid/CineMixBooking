using System.ComponentModel.DataAnnotations;

namespace CineMixBooking.ViewModels.Admin;

public class CinemaVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Cinema name is required.")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Address { get; set; }
    public string? ExistingImg { get; set; }
    public IFormFile? ImageFile { get; set; }
}