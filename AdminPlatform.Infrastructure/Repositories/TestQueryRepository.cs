using AdminPlatform.Identity.Application.Interfaces.IRepositories;
using AdminPlatform.Identity.Domain.Entities;
using AdminPlatform.Identity.Infrastructure.Data;

namespace AdminPlatform.Identity.Infrastructure.Repositories;

public class TestQueryRepository : EfCommandRepository<User>, ITestQueryRepository
{
    public TestQueryRepository(AdminPlatformDbContext context)
        : base(context)
    {
    }
    public Task<List<object>> GetActiveByOfficeAsync(int officeId)
    {
        throw new NotImplementedException();
    }
}
