using CineMixBooking.Models;
using CineMixBooking.Repositories.Interfaces;
using CineMixBooking.Services.Interfaces;
using CineMixBooking.Utility;
using CineMixBooking.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CineMixBooking.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = $"{SD.SuperAdminRole},{SD.AdminRole},{SD.SupervisorRole},{SD.EmployeeRole}")]
public class MovieController : Controller
{
    private readonly IMovieRepository _movieRepo;
    private readonly IGenericRepository<Cinema> _cinemaRepo;
    private readonly IGenericRepository<Category> _categoryRepo;
    private readonly IGenericRepository<Actor> _actorRepo;
    private readonly IGenericRepository<MovieSubImage> _subImageRepo;
    private readonly IFileService _fileService;
    private const string FolderName = "movies";

    public MovieController(
        IMovieRepository movieRepo,
        IGenericRepository<Cinema> cinemaRepo,
        IGenericRepository<Category> categoryRepo,
        IGenericRepository<Actor> actorRepo,
        IGenericRepository<MovieSubImage> subImageRepo,
        IFileService fileService)
    {
        _movieRepo = movieRepo;
        _cinemaRepo = cinemaRepo;
        _categoryRepo = categoryRepo;
        _actorRepo = actorRepo;
        _subImageRepo = subImageRepo;
        _fileService = fileService;
    }

    // GET: Admin/Movie
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var movies = await _movieRepo.GetAllMoviesWithDetailsAsync(ct);
        return View(movies);
    }

    // GET: Admin/Movie/Create
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var viewModel = new MovieVM();
        await PopulateDropdownsAsync(viewModel, ct);
        return View(viewModel);
    }

    // POST: Admin/Movie/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MovieVM model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model, ct);
            return View(model);
        }

        // 1. Upload Main Poster
        string mainImgName = await _fileService.UploadImageAsync(model.MainImgFile!, FolderName, ct);

        var movie = new Movie
        {
            Name = model.Name.Trim(),
            Description = model.Description?.Trim() ?? string.Empty,
            Price = model.Price,
            TrailerUrl = model.TrailerUrl?.Trim(),
            DateTime = model.DateTime,
            Status = model.Status,
            CinemaId = model.CinemaId,
            MainImg = mainImgName
        };

        // 2. Upload Sub-Images (if any)
        if (model.SubImgFiles != null && model.SubImgFiles.Any())
        {
            foreach (var file in model.SubImgFiles)
            {
                string subImgName = await _fileService.UploadImageAsync(file, FolderName, ct);
                movie.SubImages.Add(new MovieSubImage { Img = subImgName });
            }
        }

        // 3. Assign Categories (Many-to-Many)
        foreach (var categoryId in (model.SelectedCategoryIds ?? new List<int>()).Distinct())
        {
            movie.MovieCategories.Add(new MovieCategory { CategoryId = categoryId });
        }

        // 4. Assign Actors (Many-to-Many)
        foreach (var actorId in (model.SelectedActorIds ?? new List<int>()).Distinct())
        {
            movie.MovieActors.Add(new MovieActor { ActorId = actorId });
        }

        await _movieRepo.AddAsync(movie, ct);
        await _movieRepo.SaveChangesAsync(ct);

        TempData["ToastSuccess"] = "Movie created successfully!";
        return RedirectToAction(nameof(Index));
    }

    // GET: Admin/Movie/Edit/5
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var movie = await _movieRepo.GetMovieWithDetailsAsync(id, ct);
        if (movie == null) return NotFound();

        var viewModel = new MovieVM
        {
            Id = movie.Id,
            Name = movie.Name,
            Description = movie.Description,
            Price = movie.Price,
            TrailerUrl = movie.TrailerUrl,
            DateTime = movie.DateTime,
            Status = movie.Status,
            CinemaId = movie.CinemaId,
            ExistingMainImg = movie.MainImg,
            ExistingSubImages = movie.SubImages.ToList(),
            SelectedCategoryIds = movie.MovieCategories.Select(mc => mc.CategoryId).ToList(),
            SelectedActorIds = movie.MovieActors.Select(ma => ma.ActorId).ToList()
        };

        await PopulateDropdownsAsync(viewModel, ct);
        return View(viewModel);
    }

    // POST: Admin/Movie/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MovieVM model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            var currentMovie = await _movieRepo.GetMovieWithDetailsAsync(model.Id, ct);
            if (currentMovie != null)
            {
                model.ExistingMainImg = currentMovie.MainImg;
                model.ExistingSubImages = currentMovie.SubImages.ToList();
            }
            await PopulateDropdownsAsync(model, ct);
            return View(model);
        }

        var movie = await _movieRepo.GetMovieWithDetailsAsync(model.Id, ct);
        if (movie == null) return NotFound();

        // 1. Replace Main Poster if a new file was uploaded
        if (model.MainImgFile != null)
        {
            _fileService.DeleteImage(movie.MainImg, FolderName);
            movie.MainImg = await _fileService.UploadImageAsync(model.MainImgFile, FolderName, ct);
        }

        // 2. Append any newly uploaded Sub-Images
        if (model.SubImgFiles != null && model.SubImgFiles.Any())
        {
            foreach (var file in model.SubImgFiles)
            {
                string subImgName = await _fileService.UploadImageAsync(file, FolderName, ct);
                movie.SubImages.Add(new MovieSubImage { Img = subImgName });
            }
        }

        // 3. Update Scalar Properties
        movie.Name = model.Name.Trim();
        movie.Description = model.Description?.Trim() ?? string.Empty;
        movie.Price = model.Price;
        movie.TrailerUrl = model.TrailerUrl?.Trim();
        movie.DateTime = model.DateTime;
        movie.Status = model.Status;
        movie.CinemaId = model.CinemaId;

        // 4. Sync Categories (Clear old & add new)
        movie.MovieCategories.Clear();
        foreach (var categoryId in (model.SelectedCategoryIds ?? new List<int>()).Distinct())
        {
            movie.MovieCategories.Add(new MovieCategory { MovieId = movie.Id, CategoryId = categoryId });
        }

        // 5. Sync Actors (Clear old & add new)
        movie.MovieActors.Clear();
        foreach (var actorId in (model.SelectedActorIds ?? new List<int>()).Distinct())
        {
            movie.MovieActors.Add(new MovieActor { MovieId = movie.Id, ActorId = actorId });
        }

        _movieRepo.Update(movie);
        await _movieRepo.SaveChangesAsync(ct);

        TempData["ToastSuccess"] = "Movie updated successfully!";
        return RedirectToAction(nameof(Index));
    }

    // POST: Admin/Movie/DeleteSubImage/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSubImage(int id, CancellationToken ct)
    {
        var subImage = await _subImageRepo.GetFirstOrDefaultAsync(s => s.Id == id, ct);
        if (subImage == null)
        {
            return Json(new { success = false, message = "Image not found." });
        }

        _fileService.DeleteImage(subImage.Img, FolderName);
        _subImageRepo.Delete(subImage);
        await _subImageRepo.SaveChangesAsync(ct);

        return Json(new { success = true, message = "Sub-image removed." });
    }

    // POST: Admin/Movie/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var movie = await _movieRepo.GetMovieWithDetailsAsync(id, ct);
        if (movie == null)
        {
            return NotFound();
        }

        _fileService.DeleteImage(movie.MainImg, FolderName);
        foreach (var subImg in movie.SubImages)
        {
            _fileService.DeleteImage(subImg.Img, FolderName);
        }

        _movieRepo.Delete(movie);
        await _movieRepo.SaveChangesAsync(ct);

        TempData["ToastSuccess"] = "Movie deleted successfully!";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync(MovieVM viewModel, CancellationToken ct)
    {
        var cinemas = await _cinemaRepo.GetAllAsync(ct: ct);
        var categories = await _categoryRepo.GetAllAsync(ct: ct);
        var actors = await _actorRepo.GetAllAsync(ct: ct);

        viewModel.CinemasList = cinemas.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name
        });

        viewModel.CategoriesList = categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name
        });

        viewModel.ActorsList = actors.Select(a => new SelectListItem
        {
            Value = a.Id.ToString(),
            Text = $"{a.FirstName} {a.LastName}"
        });
    }
}