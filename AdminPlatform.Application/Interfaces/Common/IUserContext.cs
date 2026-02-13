
namespace AdminPlatform.Identity.Application.Interfaces.Common;

public interface IUserContext
{
    int UserId { get; }
    string Email { get; }
    bool IsAuthenticated { get; }
}

