using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace AdminPlatform.Identity.WebApi.Middlewares;

public class TwoFactorMiddleware
{
    private readonly RequestDelegate _next;

    public TwoFactorMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {

        // Get endpoint metadata
        var endpoint = context.GetEndpoint();

        var actionName = endpoint?.Metadata
           .GetMetadata<Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor>()?
           .ActionName;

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

        // Allow partial token for Verify2FA & Resend2FA
        var partialTokenAllowedActions = new[] { "Verify2Fa", "Resend2Fa" };
        if (partialTokenAllowedActions.Contains(actionName))
        {
            await _next(context);
            return;
        }

        // Read 2FA claims
        var is2FaEnabled = context.User.FindFirst("is_2fa_enabled")?.Value == "true";
        var is2FaVerified = context.User.FindFirst("is_2fa_verified")?.Value == "true";

        // If 2FA not enabled  allow
        if (!is2FaEnabled)
        {
            await _next(context);
            return;
        }

        // If 2FA enabled but not verified  block
        if (!is2FaVerified)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsync("Two-factor authentication required.");
            return;
        }

        // All good  continue
        await _next(context);
    }


}
