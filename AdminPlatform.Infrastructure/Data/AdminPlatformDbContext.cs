using AdminPlatform.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace AdminPlatform.Identity.Infrastructure.Data
{
    public class AdminPlatformDbContext : DbContext
    {
        public AdminPlatformDbContext(DbContextOptions<AdminPlatformDbContext> opts) : base(opts) { }
        public DbSet<UserOtp> UserOtps => Set<UserOtp>();
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
    }
}
