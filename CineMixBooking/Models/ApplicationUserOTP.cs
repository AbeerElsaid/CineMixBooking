namespace CineMixBooking.Models;

public class ApplicationUserOTP
{
    public int Id { get; set; }

    // 6-digit verification code
    public string OTPNumber { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ValidTo { get; set; }

    // Prevents reusing the same OTP more than once
    public bool IsUsed { get; set; } = false;

    // Foreign key linking this OTP to a specific user
    public string ApplicationUserId { get; set; } = string.Empty;
    public ApplicationUser ApplicationUser { get; set; } = null!;
}