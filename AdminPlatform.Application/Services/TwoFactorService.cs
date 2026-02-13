
using AdminPlatform.Identity.Application.Interfaces.IRepositories;
using AdminPlatform.Identity.Application.Interfaces.IServices;
using Microsoft.AspNetCore.DataProtection;
using OtpNet;

namespace AdminPlatform.Identity.Application.Services;

public class TwoFactorService : ITwoFactorService
{
    private readonly IUserRepository _userRepository;
    private readonly TotpService _totpService;
    private readonly IDataProtector _protector;
    private readonly IEmailService _emailService;

    public TwoFactorService(
        IUserRepository userRepository,
        TotpService totpService,
        IDataProtectionProvider provider,
        IEmailService emailService)
    {
        _userRepository = userRepository;
        _totpService = totpService;
        _protector = provider.CreateProtector("2FA_SECRET");
        _emailService = emailService;
    }

    public async Task VerifyOtpAsync(int userId, string otp)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) throw new Exception("uesr not found");

        if (user.FailedTotpAttempts >= 5)
            throw new Exception("Too many attempts. Try later.");

        var secret = _protector.Unprotect(user.TotpSecret);

        var isValid = _totpService.VerifyOtp(
            secret,
            otp,
            user.LastTotpTimeStep,
            out var step
        );

        if (!isValid)
        {
            user.FailedTotpAttempts++;
            await _userRepository.UpdateAsync(user);
            throw new Exception("Invalid OTP");
        }

        user.LastTotpTimeStep = step;
        user.FailedTotpAttempts = 0;

        await _userRepository.UpdateAsync(user);
    }

    public async Task<string> ResendOtpAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) throw new Exception("uesr not found");

        var secret = _protector.Unprotect(user.TotpSecret);
        var otp = _totpService.GenerateOtp(secret);

        return otp;
        //await _emailService.SendAsync(
        //    user.Email,
        //    "Your OTP Code",
        //    $"Your OTP is {otp}"
        //);
    }

    public async Task<string> EnableAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
            throw new Exception("User not found");

        if (user.IsTwoFactorEnabled)
            throw new Exception("2FA already enabled");

        // generate secret
        var secret = TotpSecretGenerator.Generate();

        // protect & save
        user.TotpSecret = _protector.Protect(secret);
        user.IsTwoFactorEnabled = true;
        user.FailedTotpAttempts = 0;
        user.IsTwoFactorVerified = false;

        await _userRepository.UpdateAsync(user);

        // send first OTP / setup info
        var otp = _totpService.GenerateOtp(secret);

        //await _emailService.SendAsync(
        //    user.Email,
        //    "Enable Two-Factor Authentication",
        //    $"Your OTP is {otp}"
        //);

        return otp;
    }
    public async Task<string> DisableAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
            throw new Exception("User not found");

        user.IsTwoFactorEnabled = false;
        user.IsTwoFactorVerified= false;
        user.FailedTotpAttempts = 0;
        user.LastTotpTimeStep = 0;
        user.TotpSecret = "";

        await _userRepository.UpdateAsync(user);

        return "succes fully 2fa disable.";
    }
}


