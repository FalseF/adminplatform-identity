using Microsoft.AspNetCore.Builder;


namespace AdminPlatform.Identity.WebApi.Extensions;

public static class AdminPlatformApplicationExtensions
{
    public static IApplicationBuilder UseAdminPlatform(
        this IApplicationBuilder app)
    {
        app.UseCustomCors();

        app.UseAuthentication();
        app.UseTokenValidation();
        app.UseAuthorization();
        app.UseTwoFactorAuthentication();

        return app;
    }
}