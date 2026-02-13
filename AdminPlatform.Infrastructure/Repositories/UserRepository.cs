using AdminPlatform.Identity.Application.Interfaces.IRepositories;
using AdminPlatform.Identity.Domain.Entities;
using AdminPlatform.Identity.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hive.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AdminPlatformDbContext _db;

        public UserRepository(AdminPlatformDbContext dbContext)
        {
            _db = dbContext;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User?> GetByUsernameAsync(string? username = null, string? email = null)
        {
            username = username?.Trim().ToLower();
            email = email?.Trim().ToLower();

            return await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    (!string.IsNullOrEmpty(username) && u.Username.ToLower() == username) ||
                    (!string.IsNullOrEmpty(email) && u.Email.ToLower() == email)
                );
        }

        public async Task AddAsync(User user)
        {
            await _db.Users.AddAsync(user);
            await _db.SaveChangesAsync();
        }
        public async Task UpdateAsync(User user)
        {
             _db.Users.Update(user);
            await _db.SaveChangesAsync();
        }
    }


}
