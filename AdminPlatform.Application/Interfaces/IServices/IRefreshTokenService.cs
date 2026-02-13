

using AdminPlatform.Identity.Application.DTOs;

namespace AdminPlatform.Identity.Application.Interfaces.IServices;

public interface IRefreshTokenService
{
    Task AddAsync(RefreshTokenDto token);
    Task<RefreshTokenDto?> GetValidateRefreshTokenAsync(string tokenHash);
    Task DeleteByTokenAsync(string token);
    Task DeleteByUserIdAsync(int userId);
    Task<int> RenewRefreshTokenAsync(string token, DateTime expireDate);
    Task<int> BlockRefreshTokenAsync(string token);

}
