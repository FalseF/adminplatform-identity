
namespace AdminPlatform.Identity.Application.Interfaces.IServices;

public interface ITwoFactorService
{
    Task VerifyOtpAsync(int userId, string otp);
    Task<string> ResendOtpAsync(int userId);
    Task<string> EnableAsync(int userId);
    Task<string> DisableAsync(int userId);
}

