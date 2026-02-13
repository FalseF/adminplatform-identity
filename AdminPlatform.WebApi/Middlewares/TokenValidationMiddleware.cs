using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace AdminPlatform.Identity.WebApi.Middlewares;

public class TokenValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IServiceProvider _serviceProvider;

    public TokenValidationMiddleware(RequestDelegate next, IServiceProvider serviceProvider)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var refreshToken = context.Request.Cookies["refreshToken"];
        var accessToken = context.Request.Cookies["accessToken"];
        string? bearerAccessToken = null;
        var requestPath = context.Request.Path.Value;
        var endpoint = context.GetEndpoint();

        //if (requestPath != null && requestPath.Contains("/login", StringComparison.OrdinalIgnoreCase))
        //{
        //    await _next(context);
        //    return;
        //}

        // Skip anonymous endpoints
        if (endpoint?.Metadata.GetMetadata<IAllowAnonymous>() != null)
        {
            await _next(context);
            return;
        }

        // If user not authenticated, let auth middleware handle it
        if (!context.User.Identity!.IsAuthenticated)
        {
            await _next(context);
            return;
        }

        var authorizationHeader = context.Request.Headers["Authorization"].FirstOrDefault()?.Trim(); ;
        if (!string.IsNullOrEmpty(authorizationHeader) && authorizationHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            bearerAccessToken = authorizationHeader.Substring("Bearer ".Length).Trim();
        }

        if (string.IsNullOrEmpty(refreshToken) && bearerAccessToken == null)
        {
            await _next(context);
            return;
        }
       

        if (bearerAccessToken != null && (accessToken != bearerAccessToken))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                Status = "Error",
                Message = "Your Access Token is Blocked Please Remove the access token from the authorize header and get access Token."
            });

            return;
        }

        // below section  are checked is the supper user block the token?
        // .if need then commentout the code.

        //int.TryParse(context.Request.Cookies["userId"], out var userId);
        //if (bearerAccessToken != null)
        //{
        //    using (var scope = _serviceProvider.CreateScope())
        //    {
        //        var refreshTokenService = scope.ServiceProvider.GetRequiredService<IRefreshTokenService>();
        //        var refreshRecord = await refreshTokenService.GetValidateRefreshTokenAsync(userId, refreshToken!);
        //        if (refreshRecord == null || refreshRecord.ExpiresAt < DateTime.UtcNow || refreshRecord.IsRevoke)
        //        {
        //            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        //            await context.Response.WriteAsJsonAsync(new
        //            {
        //                Status = "Error",
        //                Message = "Refresh token is invalid, expired, or revoked."
        //            });

        //            return;
        //        }
        //    }
        //}

        await _next(context);
    }
}
