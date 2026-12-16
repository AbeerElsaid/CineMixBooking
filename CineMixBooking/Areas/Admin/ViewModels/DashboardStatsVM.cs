using CineMixBooking.Models;

namespace CineMixBooking.ViewModels.Admin;

public class DashboardStatsVM
{
    public int TotalMovies { get; set; }
    public int TotalCinemas { get; set; }
    public int TotalActors { get; set; }
    public int TotalCategories { get; set; }

    public int NowShowingCount { get; set; }
    public int UpcomingCount { get; set; }
    public int ExpiredCount { get; set; }
    public IEnumerable<Movie> RecentMovies { get; set; } = Array.Empty<Movie>();
}