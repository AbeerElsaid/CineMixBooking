using CineMixBooking.Models;

namespace CineMixBooking.Repositories.Interfaces;

public interface IMovieRepository : IGenericRepository<Movie>
{
    Task<Movie?> GetMovieWithDetailsAsync(int id, CancellationToken ct = default);
    Task<IEnumerable<Movie>> GetAllMoviesWithDetailsAsync(CancellationToken ct = default);
}