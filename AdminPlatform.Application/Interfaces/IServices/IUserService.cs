

using AdminPlatform.Identity.Application.DTOs.User;

namespace AdminPlatform.Identity.Application.Interfaces.IServices;

public interface IUserService
{
    Task<UserDto?> GetByIdAsync(int id);
    Task<UserDto?> GetByUsernameAsync(string username = "", string email = "");
    Task AddAsync(UserDto user);
}
