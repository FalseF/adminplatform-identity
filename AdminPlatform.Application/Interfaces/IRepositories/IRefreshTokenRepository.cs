
using AdminPlatform.Identity.Domain.Entities;


namespace AdminPlatform.Identity.Application.Interfaces.IRepositories;

public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken token);
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash);
    Task DeleteByTokenAsync(string token);
    Task DeleteByUserIdAsync(int userId);
    Task<int> RenewRefreshTokenAsync(RefreshToken refreshToken);
    Task<int> BlockRefreshTokenAsync(RefreshToken refreshToken);
}
