using CineMixBooking.Models;

namespace CineMixBooking.Services.Interfaces;

public interface IAuditLogService
{
    /// <summary>
    /// Logs an action to the audit log.
    /// </summary>
    /// <param name="userId">The ID of the user performing the action (can be null for system actions).</param>
    /// <param name="userEmail">The email of the user performing the action.</param>
    /// <param name="userRole">The role of the user performing the action.</param>
    /// <param name="action">The action performed (e.g., "Created User", "Deleted Movie").</param>
    /// <param name="targetEntity">The type of entity affected (e.g., "User", "Movie").</param>
    /// <param name="details">Additional details about the action.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task LogActionAsync(string? userId, string userEmail, string userRole, string action, string targetEntity, string details);
}
