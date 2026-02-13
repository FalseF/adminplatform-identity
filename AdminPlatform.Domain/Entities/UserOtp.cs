
namespace AdminPlatform.Identity.Domain.Entities;

public class UserOtp
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string OtpHash { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public int AttemptCount { get; set; } = 0;
    public int MaxAttempt { get; set; } = 5;
    public bool IsUsed { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}





