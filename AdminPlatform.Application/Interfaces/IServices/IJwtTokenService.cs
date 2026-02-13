namespace AdminPlatform.Identity.Application.Interfaces.IServices;

public interface IJwtTokenService
{
    string GenerateRefreshToken();
    string GenerateToken(int userId, string username, bool is2faEnable = false, bool IsTwoFactorVerified = false);
}