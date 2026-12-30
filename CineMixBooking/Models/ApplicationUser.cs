using Microsoft.AspNetCore.Identity;

namespace CineMixBooking.Models;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    // Optional location info (useful for suggesting nearby cinemas later)
    public string? City { get; set; }
    public string? Address { get; set; }

    // Optional profile picture filename
    public string? ProfileImage { get; set; }

    // Marks the primary owner SuperAdmin for protection
    public bool IsOwner { get; set; } = false;
}