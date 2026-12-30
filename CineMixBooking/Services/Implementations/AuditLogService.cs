using CineMixBooking.Data;
using CineMixBooking.Models;
using CineMixBooking.Services.Interfaces;

namespace CineMixBooking.Services.Implementations;

public class AuditLogService : IAuditLogService
{
    private readonly ApplicationDbContext _context;

    public AuditLogService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task LogActionAsync(string? userId, string userEmail, string userRole, string action, string targetEntity, string details)
    {
        var auditLog = new AuditLog
        {
            UserId = userId,
            UserEmail = userEmail,
            UserRole = userRole,
            Action = action,
            TargetEntity = targetEntity,
            Details = details,
            Timestamp = DateTime.UtcNow
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync();
    }
}
