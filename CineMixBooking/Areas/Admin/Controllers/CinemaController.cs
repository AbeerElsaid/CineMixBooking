using CineMixBooking.Models;
using CineMixBooking.Repositories.Interfaces;
using CineMixBooking.Services.Interfaces;
using CineMixBooking.Utility;
using CineMixBooking.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineMixBooking.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = $"{SD.SuperAdminRole},{SD.AdminRole},{SD.SupervisorRole},{SD.EmployeeRole}")]
public class CinemaController : Controller
{
    private readonly IGenericRepository<Cinema> _cinemaRepo;
    private readonly IFileService _fileService;
    private const string FolderName = "cinemas";

    public CinemaController(IGenericRepository<Cinema> cinemaRepo, IFileService fileService)
    {
        _cinemaRepo = cinemaRepo;
        _fileService = fileService;
    }

    // GET: Admin/Cinema
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var cinemas = await _cinemaRepo.GetAllAsync(ct: ct);
        return View(cinemas);
    }

    // GET: Admin/Cinema/Create
    public IActionResult Create()
    {
        return View(new CinemaVM());
    }

    // POST: Admin/Cinema/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CinemaVM model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Upload image to wwwroot/images/cinemas
        string fileName = await _fileService.UploadImageAsync(model.ImageFile!, FolderName, ct);

        var cinema = new Cinema
        {
            Name = model.Name.Trim(),
            Description = model.Description?.Trim(),
            Address = model.Address?.Trim(),
            Img = fileName
        };

        await _cinemaRepo.AddAsync(cinema, ct);
        await _cinemaRepo.SaveChangesAsync(ct);

        TempData["ToastSuccess"] = "Cinema created successfully!";
        return RedirectToAction(nameof(Index));
    }

    // GET: Admin/Cinema/Edit/5
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var cinema = await _cinemaRepo.GetFirstOrDefaultAsync(c => c.Id == id, ct);
        if (cinema == null) return NotFound();

        var viewModel = new CinemaVM
        {
            Id = cinema.Id,
            Name = cinema.Name,
            Description = cinema.Description ?? string.Empty,
            Address = cinema.Address ?? string.Empty,
            ExistingImg = cinema.Img
        };

        return View(viewModel);
    }

    // POST: Admin/Cinema/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CinemaVM model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            var currentCinema = await _cinemaRepo.GetFirstOrDefaultAsync(c => c.Id == model.Id, ct);
            model.ExistingImg = currentCinema?.Img;
            return View(model);
        }

        var cinema = await _cinemaRepo.GetFirstOrDefaultAsync(c => c.Id == model.Id, ct);
        if (cinema == null) return NotFound();

        // Replace image only if a new file was uploaded
        if (model.ImageFile != null)
        {
            _fileService.DeleteImage(cinema.Img, FolderName);
            cinema.Img = await _fileService.UploadImageAsync(model.ImageFile, FolderName, ct);
        }

        cinema.Name = model.Name.Trim();
        cinema.Description = model.Description?.Trim();
        cinema.Address = model.Address?.Trim();

        _cinemaRepo.Update(cinema);
        await _cinemaRepo.SaveChangesAsync(ct);

        TempData["ToastSuccess"] = "Cinema updated successfully!";
        return RedirectToAction(nameof(Index));
    }

    // POST: Admin/Cinema/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var cinema = await _cinemaRepo.GetFirstOrDefaultAsync(c => c.Id == id, ct);
        if (cinema == null)
        {
            return NotFound();
        }

        // Delete image file from disk before deleting DB record
        _fileService.DeleteImage(cinema.Img, FolderName);

        _cinemaRepo.Delete(cinema);
        await _cinemaRepo.SaveChangesAsync(ct);

        TempData["ToastSuccess"] = "Cinema deleted successfully!";
        return RedirectToAction(nameof(Index));
    }
}