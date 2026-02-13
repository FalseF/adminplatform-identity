


using AdminPlatform.Identity.Domain.Entities;

namespace AdminPlatform.Identity.Application.Interfaces.IRepositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByUsernameAsync(string? username = null, string? email = null);
    Task AddAsync(User user);
    Task UpdateAsync(User user);
}
