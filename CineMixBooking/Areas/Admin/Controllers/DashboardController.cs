using CineMixBooking.Services.Interfaces;
using CineMixBooking.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineMixBooking.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = $"{SD.SuperAdminRole},{SD.AdminRole},{SD.SupervisorRole},{SD.EmployeeRole}")]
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