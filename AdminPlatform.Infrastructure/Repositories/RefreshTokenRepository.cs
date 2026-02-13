using AdminPlatform.Identity.Application.Interfaces.IRepositories;
using AdminPlatform.Identity.Domain.Entities;
using AdminPlatform.Identity.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace AdminPlatform.Identity.Infrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AdminPlatformDbContext _context;

    public RefreshTokenRepository(AdminPlatformDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(RefreshToken token)
    {
        await _context.RefreshTokens.AddAsync(token);
        await _context.SaveChangesAsync();
    }

    public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash)
    {
        return await _context.RefreshTokens
            .AsNoTracking()
            .FirstOrDefaultAsync(rt =>
                rt.TokenHash == tokenHash);
    }

    public async Task DeleteByTokenAsync(string tokenHash)
    {
        var tokens = await _context.RefreshTokens
            .Where(rt => rt.TokenHash == tokenHash)
            .ToListAsync();

        if (tokens.Any())
        {
            _context.RefreshTokens.RemoveRange(tokens);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteByUserIdAsync(int userId)
    {
        var tokens = await _context.RefreshTokens
            .Where(rt => rt.UserId == userId)
            .ToListAsync();

        if (tokens.Any())
        {
            _context.RefreshTokens.RemoveRange(tokens);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<int> RenewRefreshTokenAsync(RefreshToken refreshToken)
    {
        var token = await _context.RefreshTokens
            .FirstOrDefaultAsync(rt =>
                rt.TokenHash == refreshToken.TokenHash);

        if (token == null)
            return 0;

        token.ExpiresAt = refreshToken.ExpiresAt;
        return await _context.SaveChangesAsync();
    }

    public async Task<int> BlockRefreshTokenAsync(RefreshToken refreshToken)
    {
        await _context.RefreshTokens
                .Where(rt => rt.UserId == refreshToken.UserId)
                .ExecuteUpdateAsync(s =>
                    s.SetProperty(rt => rt.IsRevoke, true));

        return await _context.SaveChangesAsync();
    }
}

