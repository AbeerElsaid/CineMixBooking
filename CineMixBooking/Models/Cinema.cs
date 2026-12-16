namespace CineMixBooking.Models;

public class Cinema
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string Img { get; set; } = string.Empty;

    // One Cinema has many Movies
    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
