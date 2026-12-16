namespace CineMixBooking.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Many-to-Many with Movie via MovieCategory
    public ICollection<MovieCategory> MovieCategories { get; set; } = new List<MovieCategory>();
}
