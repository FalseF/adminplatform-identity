

using System.Security.Cryptography;
using System.Text;
using AdminPlatform.Identity.Application.Interfaces.IRepositories;
using AdminPlatform.Identity.Application.Interfaces.IServices;
using AdminPlatform.Identity.Domain.Entities;

namespace AdminPlatform.Identity.Application.Services;

public class OtpService : IOtpService
{
    private readonly IUserOtpRepository _otpRepo;

    public OtpService(IUserOtpRepository otpRepo)
    {
        _otpRepo = otpRepo;
    }
    public string GenerateOtp()
        => RandomNumberGenerator.GetInt32(100000, 999999).ToString();

    public string HashOtp(string otp)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(otp));
        return Convert.ToBase64String(bytes);
    }
    public async Task CreateAsync(int userId, string optHas, DateTime expireDate)
    {
        await _otpRepo.CreateAsync(new UserOtp
        {
            UserId = userId,
            OtpHash = optHas,
            ExpiresAt = expireDate,
        });
    }
}
