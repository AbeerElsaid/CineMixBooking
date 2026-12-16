using CineMixBooking.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CineMixBooking.ViewModels.Customer;

public class CustomerHomeVM
{
    // Movies displayed in the grid
    public IEnumerable<Movie> Movies { get; set; } = new List<Movie>();

    // Featured movie for the top Hero Banner
    public Movie? FeaturedMovie { get; set; }

    // Filter & Search inputs (from query string)
    public string? SearchTerm { get; set; }
    public int? CategoryId { get; set; }
    public int? CinemaId { get; set; }
    public MovieStatus? Status { get; set; }

    // Dropdown lists for filtering
    public IEnumerable<SelectListItem> CategoriesList { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> CinemasList { get; set; } = new List<SelectListItem>();
}