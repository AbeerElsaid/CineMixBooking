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
public class ActorController : Controller
{
    private readonly IGenericRepository<Actor> _actorRepo;
    private readonly IFileService _fileService;
    private const string FolderName = "actors";

    public ActorController(IGenericRepository<Actor> actorRepo, IFileService fileService)
    {
        _actorRepo = actorRepo;
        _fileService = fileService;
    }

    // GET: Admin/Actor
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var actors = await _actorRepo.GetAllAsync(ct: ct);
        return View(actors);
    }

    // GET: Admin/Actor/Create
    public IActionResult Create()
    {
        return View(new ActorVM());
    }

    // POST: Admin/Actor/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ActorVM model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string fileName = await _fileService.UploadImageAsync(model.ImageFile!, FolderName, ct);

        var actor = new Actor
        {
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim(),
            Bio = model.Bio?.Trim(),
            News = model.News?.Trim(),
            Img = fileName
        };

        await _actorRepo.AddAsync(actor, ct);
        await _actorRepo.SaveChangesAsync(ct);

        TempData["ToastSuccess"] = "Actor created successfully!";
        return RedirectToAction(nameof(Index));
    }

    // GET: Admin/Actor/Edit/5
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var actor = await _actorRepo.GetFirstOrDefaultAsync(a => a.Id == id, ct);
        if (actor == null) return NotFound();

        var viewModel = new ActorVM
        {
            Id = actor.Id,
            FirstName = actor.FirstName,
            LastName = actor.LastName,
            Bio = actor.Bio ?? string.Empty,
            News = actor.News ?? string.Empty,
            ExistingImg = actor.Img
        };

        return View(viewModel);
    }

    // POST: Admin/Actor/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ActorVM model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            var currentActor = await _actorRepo.GetFirstOrDefaultAsync(a => a.Id == model.Id, ct);
            model.ExistingImg = currentActor?.Img;
            return View(model);
        }

        var actor = await _actorRepo.GetFirstOrDefaultAsync(a => a.Id == model.Id, ct);
        if (actor == null) return NotFound();

        if (model.ImageFile != null)
        {
            _fileService.DeleteImage(actor.Img, FolderName);
            actor.Img = await _fileService.UploadImageAsync(model.ImageFile, FolderName, ct);
        }

        actor.FirstName = model.FirstName.Trim();
        actor.LastName = model.LastName.Trim();
        actor.Bio = model.Bio?.Trim();
        actor.News = model.News?.Trim();

        _actorRepo.Update(actor);
        await _actorRepo.SaveChangesAsync(ct);

        TempData["ToastSuccess"] = "Actor updated successfully!";
        return RedirectToAction(nameof(Index));
    }

    // POST: Admin/Actor/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var actor = await _actorRepo.GetFirstOrDefaultAsync(a => a.Id == id, ct);
        if (actor == null)
        {
            return NotFound();
        }

        _fileService.DeleteImage(actor.Img, FolderName);

        _actorRepo.Delete(actor);
        await _actorRepo.SaveChangesAsync(ct);

        TempData["ToastSuccess"] = "Actor deleted successfully!";
        return RedirectToAction(nameof(Index));
    }
}