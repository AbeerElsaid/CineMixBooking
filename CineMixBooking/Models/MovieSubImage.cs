namespace CineMixBooking.Models;

public class MovieSubImage
{
    public int Id { get; set; }
    public string Img { get; set; } = string.Empty;

    // Foreign Key: Movie (One-to-Many)
    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;
}
