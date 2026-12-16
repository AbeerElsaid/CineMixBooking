namespace CineMixBooking.Models;

public class Actor
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? News { get; set; }
    public string Img { get; set; } = string.Empty;

    // Many-to-Many with Movie via MovieActor
    public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
}
