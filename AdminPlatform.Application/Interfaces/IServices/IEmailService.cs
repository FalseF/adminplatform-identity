
namespace AdminPlatform.Identity.Application.Interfaces.IServices;

public interface IEmailService
{
    Task SendOtpAsync(string to, string otp);
}