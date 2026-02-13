
namespace AdminPlatform.Identity.Application.Interfaces.IServices;

public interface IUnitOfWork
{
    Task SaveChangesAsync();
}

