using AdminPlatform.Identity.Application.DTOs.User;
using AdminPlatform.Identity.Application.Interfaces.IRepositories;
using AdminPlatform.Identity.Application.Interfaces.IServices;
using AdminPlatform.Identity.Domain.Entities;

namespace AdminPlatform.Identity.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    public async Task AddAsync(UserDto user)
    {
        var entity = new User
        {
            Email = user.Email,
            Username = user.Username,
            IsTwoFactorEnabled = user.IsTwoFactorEnabled, 
            IsTwoFactorVerified = user.IsTwoFactorVerified,
            PasswordHash = user.PasswordHash
        };
       await _userRepository.AddAsync(entity);
    }
    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) {
            return null;
        }

        var dto = new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username,
            IsTwoFactorEnabled = user.IsTwoFactorEnabled,
            FailedTotpAttempts = user.FailedTotpAttempts,
            IsTwoFactorVerified = user.IsTwoFactorVerified,
            TotpSecret = user.TotpSecret,
            LastTotpTimeStep = user.LastTotpTimeStep,
        };

        return dto;
    }

    public async Task<UserDto?> GetByUsernameAsync(string username = "", string email = "")
    {
        var user = await _userRepository.GetByUsernameAsync(username, email);
        if (user == null)
        {
            return null;
        }

        var dto = new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username,
            IsTwoFactorEnabled = user.IsTwoFactorEnabled,
            FailedTotpAttempts = user.FailedTotpAttempts,
            IsTwoFactorVerified= user.IsTwoFactorVerified,
            TotpSecret = user.TotpSecret,
            LastTotpTimeStep = user.LastTotpTimeStep,
            PasswordHash = user.PasswordHash,
        };

        return dto;
    }
}
