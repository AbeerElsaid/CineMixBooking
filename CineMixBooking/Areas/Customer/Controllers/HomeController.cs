using CineMixBooking.Models;
using CineMixBooking.Repositories.Interfaces;
using CineMixBooking.ViewModels.Customer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CineMixBooking.Areas.Customer.Controllers;

[Area("Customer")]
public class HomeController : Controller
{
    private readonly IMovieRepository _movieRepo;
    private readonly IGenericRepository<Category> _categoryRepo;
    private readonly IGenericRepository<Cinema> _cinemaRepo;

    public HomeController(
        IMovieRepository movieRepo,
        IGenericRepository<Category> categoryRepo,
        IGenericRepository<Cinema> cinemaRepo)
    {
        _movieRepo = movieRepo;
        _categoryRepo = categoryRepo;
        _cinemaRepo = cinemaRepo;
    }

    // GET: Customer/Home/Index (or root /)
    public async Task<IActionResult> Index(
        string? searchTerm,
        int? categoryId,
        int? cinemaId,
        MovieStatus? status,
        CancellationToken ct)
    {
        // 1. Load all movies with Cinema, Categories, and Actors
        var allMovies = await _movieRepo.GetAllMoviesWithDetailsAsync(ct);

        // 2. Pick a featured movie for the top Hero Banner (prefer NowShowing)
        var featuredMovie = allMovies.FirstOrDefault(m => m.Status == MovieStatus.NowShowing)
                            ?? allMovies.FirstOrDefault();

        // 3. Apply Search & Filters in memory
        var filteredMovies = allMovies.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            string term = searchTerm.Trim();
            filteredMovies = filteredMovies.Where(m =>
                m.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (m.Description != null && m.Description.Contains(term, StringComparison.OrdinalIgnoreCase)));
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            filteredMovies = filteredMovies.Where(m =>
                m.MovieCategories.Any(mc => mc.CategoryId == categoryId.Value));
        }

        if (cinemaId.HasValue && cinemaId.Value > 0)
        {
            filteredMovies = filteredMovies.Where(m => m.CinemaId == cinemaId.Value);
        }

        if (status.HasValue)
        {
            filteredMovies = filteredMovies.Where(m => m.Status == status.Value);
        }

        // 4. Populate filter dropdowns
        var categories = await _categoryRepo.GetAllAsync(ct: ct);
        var cinemas = await _cinemaRepo.GetAllAsync(ct: ct);

        var viewModel = new CustomerHomeVM
        {
            Movies = filteredMovies.ToList(),
            FeaturedMovie = featuredMovie,
            SearchTerm = searchTerm,
            CategoryId = categoryId,
            CinemaId = cinemaId,
            Status = status,
            CategoriesList = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }),
            CinemasList = cinemas.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            })
        };

        return View(viewModel);
    }

    [HttpGet]
    [ActionName("NotFound")]
    public IActionResult NotFoundView()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View("~/Views/Shared/NotFound.cshtml");
    }

    [HttpGet]
    public IActionResult BookTicket(int id)
    {
        return NotFound();
    }

    // GET: Customer/Home/Details/5
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var movie = await _movieRepo.GetMovieWithDetailsAsync(id, ct);
        if (movie == null) return NotFound();

        // Get up to 4 related movies (same cinema or sharing a category, excluding current movie)
        var allMovies = await _movieRepo.GetAllMoviesWithDetailsAsync(ct);
        var currentCategoryIds = movie.MovieCategories.Select(mc => mc.CategoryId).ToHashSet();

        var relatedMovies = allMovies
            .Where(m => m.Id != movie.Id &&
                       (m.CinemaId == movie.CinemaId ||
                        m.MovieCategories.Any(mc => currentCategoryIds.Contains(mc.CategoryId))))
            .Take(4)
            .ToList();

        var viewModel = new MovieDetailsVM
        {
            Movie = movie,
            RelatedMovies = relatedMovies
        };

        return View(viewModel);
    }
}