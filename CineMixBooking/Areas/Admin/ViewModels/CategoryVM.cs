using System.ComponentModel.DataAnnotations;

namespace CineMixBooking.ViewModels.Admin;

public class CategoryVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    public string Name { get; set; } = string.Empty;
}