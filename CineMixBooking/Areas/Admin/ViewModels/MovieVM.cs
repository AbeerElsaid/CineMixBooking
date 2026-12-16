using System.ComponentModel.DataAnnotations;
using CineMixBooking.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CineMixBooking.ViewModels.Admin;

public class MovieVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Movie name is required.")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required(ErrorMessage = "Ticket price is required.")]
    [Range(1, 10000, ErrorMessage = "Ticket price must be between 1 and 10000.")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Status is required.")]
    public MovieStatus Status { get; set; }

    [Required(ErrorMessage = "Show date and time is required.")]
    public DateTime DateTime { get; set; } = System.DateTime.Now;

    public string? TrailerUrl { get; set; }

    [Required(ErrorMessage = "Please select a cinema.")]
    [Range(1, 10000, ErrorMessage = "Please select a cinema.")]
    public int CinemaId { get; set; }

    public string? ExistingMainImg { get; set; }
    public IFormFile? MainImgFile { get; set; }

    public List<MovieSubImage> ExistingSubImages { get; set; } = new();
    public List<IFormFile>? SubImgFiles { get; set; }

    public List<int>? SelectedCategoryIds { get; set; }
    public List<int>? SelectedActorIds { get; set; }

    public IEnumerable<SelectListItem> CinemasList { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> CategoriesList { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> ActorsList { get; set; } = new List<SelectListItem>();
}