

namespace AdminPlatform.Identity.Application.Interfaces.IRepositories;

public interface ITestQueryRepository
{
    Task<List<Object>> GetActiveByOfficeAsync(int officeId);
}
