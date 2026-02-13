

namespace AdminPlatform.Identity.Application.Interfaces.IServices;

public interface IOtpService
{
    string GenerateOtp();
    string HashOtp(string otp);
    //Task CreateAsync(UserOtp otp);
    Task CreateAsync(int userId, string optHas, DateTime expireDate);



}