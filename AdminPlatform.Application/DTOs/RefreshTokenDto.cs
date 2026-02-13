

namespace AdminPlatform.Identity.Application.DTOs;

public class RefreshTokenDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string TokenHash { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsRevoke { get; set; } = false;
}
