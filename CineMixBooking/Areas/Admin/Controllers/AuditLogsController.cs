using CineMixBooking.Data;
using CineMixBooking.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineMixBooking.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = SD.SuperAdminRole)]
public class AuditLogsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AuditLogsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Admin/AuditLogs
    public async Task<IActionResult> Index(string? filterAction = null, string? filterEmail = null, DateTime? filterDate = null)
    {
        var query = _context.AuditLogs.AsQueryable();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(filterAction))
        {
            query = query.Where(a => a.Action.Contains(filterAction));
        }

        if (!string.IsNullOrWhiteSpace(filterEmail))
        {
            query = query.Where(a => a.UserEmail.Contains(filterEmail));
        }

        if (filterDate.HasValue)
        {
            var startOfDay = filterDate.Value.Date;
            var endOfDay = startOfDay.AddDays(1).AddTicks(-1);
            query = query.Where(a => a.Timestamp >= startOfDay && a.Timestamp <= endOfDay);
        }

        // Order by newest first
        var logs = await query.OrderByDescending(a => a.Timestamp).ToListAsync();

        // Get distinct actions for dropdown
        var actions = await _context.AuditLogs
            .Select(a => a.Action)
            .Distinct()
            .OrderBy(a => a)
            .ToListAsync();

        ViewBag.FilterAction = filterAction;
        ViewBag.FilterEmail = filterEmail;
        ViewBag.FilterDate = filterDate;
        ViewBag.Actions = actions;

        return View(logs);
    }

    // GET: Admin/AuditLogs/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var log = await _context.AuditLogs.FirstOrDefaultAsync(m => m.Id == id);
        if (log == null)
            return NotFound();

        return View(log);
    }
}
