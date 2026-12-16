using CineMixBooking.ViewModels.Admin;

namespace CineMixBooking.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardStatsVM> GetDashboardStatsAsync(CancellationToken ct = default);
}