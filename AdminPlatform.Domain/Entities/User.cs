
using AdminPlatform.Identity.Domain.Common;

namespace AdminPlatform.Identity.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string Username { get; set; } = null!;
    public bool IsTwoFactorEnabled { get; set; } = false;
    public bool IsTwoFactorVerified { get; set; } = false;
    public bool Is2FaEnabled { get; set; } = false;
    public bool Is2FaVerified { get; set; } = false;
    public int FailedTotpAttempts { get; set; } = 0;
    public string TotpSecret { get; set; } = null!;
    public long LastTotpTimeStep { get; set; } = 0;

}
