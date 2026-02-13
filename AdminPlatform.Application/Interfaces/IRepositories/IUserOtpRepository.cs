
using AdminPlatform.Identity.Domain.Entities;

namespace AdminPlatform.Identity.Application.Interfaces.IRepositories;

public interface IUserOtpRepository
{
    Task CreateAsync(UserOtp otp);
    Task<UserOtp?> GetActiveAsync(int userId);
    Task UpdateAsync(UserOtp otp);
    Task DeleteExpiredAsync();
}
