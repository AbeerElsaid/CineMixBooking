namespace CineMixBooking.Models;

public class Movie
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public MovieStatus Status { get; set; }
    public DateTime DateTime { get; set; }
    public string MainImg { get; set; } = string.Empty;
    public string? TrailerUrl { get; set; }

    // Foreign Key: Cinema (One-to-Many)
    public int CinemaId { get; set; }
    public Cinema Cinema { get; set; } = null!;

    // Navigation Properties
    public ICollection<MovieSubImage> SubImages { get; set; } = new List<MovieSubImage>();
    public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
    public ICollection<MovieCategory> MovieCategories { get; set; } = new List<MovieCategory>();
}
