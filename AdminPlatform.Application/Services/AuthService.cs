
using AdminPlatform.Identity.Application.DTOs.User;
using AdminPlatform.Identity.Application.Interfaces.IServices;


namespace AdminPlatform.Identity.Application.Services;

public class AuthService : IAuthService
{
    private readonly ITwoFactorService _twoFactorService;
    private readonly IUserService _userService;

    public AuthService(ITwoFactorService twoFactorService,
        IUserService userService)
    {
        _twoFactorService = twoFactorService;
        _userService = userService;
    }

    public async Task<UserDto?> LoginAsync(string email, string password)
    {
        var userDto = await _userService.GetByUsernameAsync(email,email);
        if (userDto == null || !BCrypt.Net.BCrypt.Verify(password, userDto.PasswordHash))
            return null;

        return userDto;
    }

    public async Task<string> RegisterAsync(UserDto dto)
    {
        var userDto = await _userService.GetByUsernameAsync(dto.Username,dto.Email);
        if(userDto != null)
        {
            return "This username already exist!";
        }

        dto.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.PasswordHash);
        await _userService.AddAsync(dto);

        return "User Successfully Registered!";
    }

    public async Task Verify2FaAsync(int userId, string otp)
    {
        await _twoFactorService.VerifyOtpAsync(userId, otp);
    }

    public async Task<string> Resend2FaAsync(int userId)
    {
        return await _twoFactorService.ResendOtpAsync(userId);
    }
    public async Task<string> EnableTwoFactorAsync(int userId)
    {
        return await _twoFactorService.EnableAsync(userId);
    }
    public async Task<string> DisableTwoFactorAsync(int userId)
    {
        return await _twoFactorService.DisableAsync(userId);
    }
   
}
