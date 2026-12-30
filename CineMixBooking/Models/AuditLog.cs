namespace CineMixBooking.Models;

public class AuditLog
{
    public int Id { get; set; }

    // User who performed the action (can be null for system actions)
    public string? UserId { get; set; }

    // Email of the user for reference (for efficiency in reports)
    public string UserEmail { get; set; } = string.Empty;

    // Role of the user who performed the action
    public string UserRole { get; set; } = string.Empty;

    // Action performed (e.g., "Created User", "Locked User", "Deleted Movie")
    public string Action { get; set; } = string.Empty;

    // Type of entity affected (e.g., "User", "Movie", "Cinema", "Actor", "Category")
    public string TargetEntity { get; set; } = string.Empty;

    // Additional details about the action
    public string Details { get; set; } = string.Empty;

    // When the action occurred (always UTC)
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
