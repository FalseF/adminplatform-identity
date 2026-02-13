
using AdminPlatform.Identity.Application.Interfaces.IRepositories;
using AdminPlatform.Identity.Application.Interfaces.IServices;
using AdminPlatform.Identity.Application.Services;
using AdminPlatform.Identity.Infrastructure.Repositories;
using Hive.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc.Controllers;
using AdminPlatform.Identity.Application.Interfaces.Common;
using AdminPlatform.WebApi.Common;

namespace AdminPlatform.Identity.WebApi.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
    {

        services.AddMemoryCache();

        services.AddHttpContextAccessor();
        services.AddScoped<IUserContext, UserContext>();
        services.AddScoped(typeof(ICommandRepository<>), typeof(EfCommandRepository<>));

        services.AddScoped<IJwtTokenService>(_ =>
        new JwtTokenService(
            config["JwtSettings:SecretKey"],
            int.Parse(config["JwtSettings:ExpirationMinutes"])
        ));

        // services.AddScoped<ILogService, LogService>();

        services.AddScoped<IRefreshTokenService, RefresTokenService>();
        services.AddScoped<ITwoFactorService, TwoFactorService>();
        services.AddScoped<IOtpService, OtpService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IUserOtpRepository, UserOtpRepository>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<TotpService>();

        // Repositories
        services.AddScoped<IUserRepository,UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();


        return services;
    }

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration config)
    {
        var key = Encoding.UTF8.GetBytes(config["JwtSettings:SecretKey"]);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = config["JwtSettings:Issuer"],
                ValidateAudience = true,
                ValidAudience = config["JwtSettings:Audience"],
                ValidateLifetime = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuerSigningKey = true,
                RoleClaimType = ClaimTypes.Role,

                ClockSkew = TimeSpan.Zero
            };
            //options.Events = new JwtBearerEvents
            //{
            //    OnTokenValidated = context =>
            //    {
            //        var user = context.Principal;

            //        var endpoint = context.HttpContext.GetEndpoint();

            //        // Allow Verify2FA endpoint with partial token
            //        var actionName = endpoint?.Metadata
            //                    .GetMetadata<ControllerActionDescriptor>()?
            //                    .ActionName;

            //        if (actionName == "Verify2Fa"  || actionName == "Resend2Fa")
            //        {
            //            return Task.CompletedTask;
            //        }

            //        var is2FaEnabled =
            //            user?.FindFirst("is_2fa_enabled")?.Value == "true";

            //        var IsTwoFactorVerified =
            //            user?.FindFirst("is_2fa_verified")?.Value == "true";

            //        // 2FA enabled but NOT verified  REJECT TOKEN
            //        if (is2FaEnabled && !IsTwoFactorVerified)
            //        {
            //            context.Fail("2FA verification required.");
            //        }

            //        return Task.CompletedTask;
            //    }
            //};
        });

        services.AddAuthorization();
        return services;
    }

    public static IServiceCollection AddCustomCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                policy.WithOrigins(
                        "https://localhost:3000", "https://localhost:3001", "https://localhost:3002",
                        "http://localhost:3000", "http://localhost:3001", "http://localhost:3002"
                    )
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        return services;
    }
}
