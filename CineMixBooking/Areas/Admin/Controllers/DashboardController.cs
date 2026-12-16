using CineMixBooking.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CineMixBooking.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var stats = await _dashboardService.GetDashboardStatsAsync(ct);
        return View(stats);
    }
}