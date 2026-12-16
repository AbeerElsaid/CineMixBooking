using CineMixBooking.Data;
using CineMixBooking.Models;
using CineMixBooking.Repositories.Implementations;
using CineMixBooking.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CineMixBooking.Repositories.Implementations;

public class MovieRepository : GenericRepository<Movie>, IMovieRepository
{
    public MovieRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Movie?> GetMovieWithDetailsAsync(int id, CancellationToken ct = default)
    {
        return await _dbSet
            .Include(m => m.Cinema)
            .Include(m => m.SubImages)
            .Include(m => m.MovieActors)
                .ThenInclude(ma => ma.Actor)
            .Include(m => m.MovieCategories)
                .ThenInclude(mc => mc.Category)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
    }

    public async Task<IEnumerable<Movie>> GetAllMoviesWithDetailsAsync(CancellationToken ct = default)
    {
        return await _dbSet
            .Include(m => m.Cinema)
            .Include(m => m.MovieCategories)
                .ThenInclude(mc => mc.Category)
            .ToListAsync(ct);
    }
}
