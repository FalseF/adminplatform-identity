using AdminPlatform.Identity.WebApi.Middlewares;
using Microsoft.AspNetCore.Builder;

namespace AdminPlatform.Identity.WebApi.Extensions;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseTokenValidation(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<TokenValidationMiddleware>();
    }
    public static IApplicationBuilder UseTwoFactorAuthentication(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<TwoFactorMiddleware>();
    }
    public static IApplicationBuilder UseCustomCors(this IApplicationBuilder app)
    {
        return app.UseCors("AllowFrontend");
    }
}
