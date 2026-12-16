using CineMixBooking.Models;

namespace CineMixBooking.ViewModels.Customer;

public class MovieDetailsVM
{
    public Movie Movie { get; set; } = null!;
    public IEnumerable<Movie> RelatedMovies { get; set; } = new List<Movie>();
}