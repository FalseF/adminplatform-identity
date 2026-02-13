
namespace AdminPlatform.Identity.Application.DTOs.User;

public class UserDto
{
    public int Id { get; set; }
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string Username { get; set; } = null!;
    public bool IsTwoFactorEnabled { get; set; } = false;
    public bool IsTwoFactorVerified { get; set; } = false;
    public int FailedTotpAttempts { get; set; } = 0;
    public string TotpSecret { get; set; } = null!;
    public long LastTotpTimeStep { get; set; } = 0;
}
