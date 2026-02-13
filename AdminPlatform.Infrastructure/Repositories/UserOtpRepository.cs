
using AdminPlatform.Identity.Application.Interfaces.IRepositories;
using AdminPlatform.Identity.Domain.Entities;
using AdminPlatform.Identity.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Data;


namespace AdminPlatform.Identity.Infrastructure.Repositories;

public class UserOtpRepository : IUserOtpRepository
{
    private readonly AdminPlatformDbContext _db;

    public UserOtpRepository(AdminPlatformDbContext db)
    {
        _db = db;
    }

    public async Task CreateAsync(UserOtp otp)
    {
        // invalidate old OTPs
        var old = _db.UserOtps.Where(x => x.UserId == otp.UserId && !x.IsUsed);
        foreach (var o in old) o.IsUsed = true;

        _db.UserOtps.Add(otp);
        await _db.SaveChangesAsync();
    }

    public Task<UserOtp?> GetActiveAsync(int userId)
    {
        return _db.UserOtps
            .Where(x => x.UserId == userId && !x.IsUsed)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task UpdateAsync(UserOtp otp)
    {
        _db.UserOtps.Update(otp);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteExpiredAsync()
    {
        var expired = _db.UserOtps
            .Where(x => x.ExpiresAt < DateTime.UtcNow || x.IsUsed);

        _db.UserOtps.RemoveRange(expired);
        await _db.SaveChangesAsync();
    }
}
