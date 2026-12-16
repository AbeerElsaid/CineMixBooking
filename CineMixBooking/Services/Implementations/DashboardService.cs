using CineMixBooking.Models;
using CineMixBooking.Repositories.Interfaces;
using CineMixBooking.Services.Interfaces;
using CineMixBooking.ViewModels.Admin;

namespace CineMixBooking.Services.Implementations;

public class DashboardService : IDashboardService
{
    private readonly IGenericRepository<Movie> _movieRepo;
    private readonly IGenericRepository<Cinema> _cinemaRepo;
    private readonly IGenericRepository<Actor> _actorRepo;
    private readonly IGenericRepository<Category> _categoryRepo;
    private readonly IMovieRepository _movieDetailsRepo;

    public DashboardService(
        IGenericRepository<Movie> movieRepo,
        IGenericRepository<Cinema> cinemaRepo,
        IGenericRepository<Actor> actorRepo,
        IGenericRepository<Category> categoryRepo,
        IMovieRepository movieDetailsRepo)
    {
        _movieRepo = movieRepo;
        _cinemaRepo = cinemaRepo;
        _actorRepo = actorRepo;
        _categoryRepo = categoryRepo;
        _movieDetailsRepo = movieDetailsRepo;
    }

    public async Task<DashboardStatsVM> GetDashboardStatsAsync(CancellationToken ct = default)
    {
        var recentMovies = await _movieDetailsRepo.GetAllMoviesWithDetailsAsync(ct);
        return new DashboardStatsVM
        {
            TotalMovies = await _movieRepo.CountAsync(ct: ct),
            TotalCinemas = await _cinemaRepo.CountAsync(ct: ct),
            TotalActors = await _actorRepo.CountAsync(ct: ct),
            TotalCategories = await _categoryRepo.CountAsync(ct: ct),

            NowShowingCount = await _movieRepo.CountAsync(m => m.Status == MovieStatus.NowShowing, ct),
            UpcomingCount = await _movieRepo.CountAsync(m => m.Status == MovieStatus.Upcoming, ct),
            ExpiredCount = await _movieRepo.CountAsync(m => m.Status == MovieStatus.Expired, ct),
            RecentMovies = recentMovies.OrderByDescending(movie => movie.DateTime).Take(6).ToList()
        };
    }
}