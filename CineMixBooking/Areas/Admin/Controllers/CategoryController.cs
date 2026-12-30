using CineMixBooking.Models;
using CineMixBooking.Repositories.Interfaces;
using CineMixBooking.Utility;
using CineMixBooking.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineMixBooking.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = $"{SD.SuperAdminRole},{SD.AdminRole},{SD.SupervisorRole},{SD.EmployeeRole}")]
public class CategoryController : Controller
{
    private readonly IGenericRepository<Category> _categoryRepo;

    public CategoryController(IGenericRepository<Category> categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    // GET: Admin/Category
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var categories = await _categoryRepo.GetAllAsync(ct: ct);
        return View(categories);
    }

    // GET: Admin/Category/Create
    public IActionResult Create()
    {
        return View(new CategoryVM());
    }

    // POST: Admin/Category/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryVM model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var category = new Category
        {
            Name = model.Name.Trim()
        };

        await _categoryRepo.AddAsync(category, ct);
        await _categoryRepo.SaveChangesAsync(ct);

        TempData["ToastSuccess"] = "Category created successfully!";
        return RedirectToAction(nameof(Index));
    }

    // GET: Admin/Category/Edit/5
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var category = await _categoryRepo.GetFirstOrDefaultAsync(c => c.Id == id, ct);
        if (category == null) return NotFound();

        var viewModel = new CategoryVM
        {
            Id = category.Id,
            Name = category.Name
        };

        return View(viewModel);
    }

    // POST: Admin/Category/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryVM model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var category = await _categoryRepo.GetFirstOrDefaultAsync(c => c.Id == model.Id, ct);
        if (category == null) return NotFound();

        category.Name = model.Name.Trim();

        _categoryRepo.Update(category);
        await _categoryRepo.SaveChangesAsync(ct);

        TempData["ToastSuccess"] = "Category updated successfully!";
        return RedirectToAction(nameof(Index));
    }

    // POST: Admin/Category/Delete/5 (Called via SweetAlert AJAX or Form)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var category = await _categoryRepo.GetFirstOrDefaultAsync(c => c.Id == id, ct);
        if (category == null)
        {
            return NotFound();
        }

        _categoryRepo.Delete(category);
        await _categoryRepo.SaveChangesAsync(ct);

        TempData["ToastSuccess"] = "Category deleted successfully!";
        return RedirectToAction(nameof(Index));
    }
}