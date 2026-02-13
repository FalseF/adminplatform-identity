

using AdminPlatform.Identity.Application.Interfaces.IRepositories;

namespace AdminPlatform.Identity.Infrastructure.Repositories;

public class OtpCleanupJob
{
    private readonly IUserOtpRepository _repo;

    public OtpCleanupJob(IUserOtpRepository repo)
    {
        _repo = repo;
    }

    public async Task Run()
    {
        await _repo.DeleteExpiredAsync();
    }
}
