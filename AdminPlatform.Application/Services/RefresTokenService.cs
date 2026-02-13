using AdminPlatform.Identity.Application.DTOs;
using AdminPlatform.Identity.Application.Interfaces.IRepositories;
using AdminPlatform.Identity.Application.Interfaces.IServices;
using AdminPlatform.Identity.Domain.Entities;

namespace AdminPlatform.Identity.Application.Services;

public class RefresTokenService : IRefreshTokenService
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public RefresTokenService(IRefreshTokenRepository refreshTokenRepository)
    {
        _refreshTokenRepository = refreshTokenRepository;
    }
    public Task AddAsync(RefreshTokenDto token)
    {
        var enity = new RefreshToken
        {
            Id = token.Id,
            UserId = token.UserId,
            TokenHash = token.TokenHash,
            IsRevoke = token.IsRevoke,
            CreatedAt = token.CreatedAt,
            ExpiresAt = token.ExpiresAt,
        };
        return _refreshTokenRepository.AddAsync(enity);
    }

    public async Task<int> BlockRefreshTokenAsync(string token)
    {
        var entity = new RefreshToken
        {
            TokenHash = token,
            IsRevoke = true
        };

        return await _refreshTokenRepository.BlockRefreshTokenAsync(entity);
    }

    public async Task DeleteByTokenAsync(string token) => await _refreshTokenRepository.DeleteByTokenAsync(token);

    public async Task DeleteByUserIdAsync(int userId) => await _refreshTokenRepository.DeleteByUserIdAsync(userId);

    public async Task<RefreshTokenDto?> GetValidateRefreshTokenAsync(string tokenHash)
    {
        var entity = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash);
        if (entity == null) return null;
        var dto = new RefreshTokenDto
        {
            Id = entity.Id,
            UserId = entity.UserId,
            TokenHash = entity.TokenHash,
            IsRevoke = entity.IsRevoke,
            CreatedAt = entity.CreatedAt,
            ExpiresAt = entity.ExpiresAt,
        };
        return dto;
    }

    public async Task<int> RenewRefreshTokenAsync(string token, DateTime expireDate)
    {
        var entity = new RefreshToken
        {
            TokenHash = token,
            ExpiresAt = expireDate,
        };

        return await _refreshTokenRepository.RenewRefreshTokenAsync(entity);

    }
}

