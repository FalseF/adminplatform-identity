
using AdminPlatform.Identity.Application.DTOs.User;

namespace AdminPlatform.Identity.Application.Interfaces.IServices;

public interface IAuthService
{
    Task<string> RegisterAsync(UserDto dto);
    Task<UserDto?> LoginAsync(string email, string password);
    Task<string> Resend2FaAsync(int userId);
    Task Verify2FaAsync(int userId, string otp);
    Task<string> EnableTwoFactorAsync(int userId);
    Task<string> DisableTwoFactorAsync(int userId);
}