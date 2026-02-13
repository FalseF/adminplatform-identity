using AdminPlatform.Identity.Application.DTOs.User;
using AdminPlatform.Identity.Application.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AdminPlatform.Identity.Application.Interfaces.IServices;
using AdminPlatform.Identity.Domain.Entities;

namespace AdminPlatform.WebApi.Controllers;

[ApiController]
[Route("api/token/[controller]")]
public class TokenController : ControllerBase
{
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly IUserService _userService;
    private readonly IJwtTokenService _tokenService;

    public TokenController(IRefreshTokenService refreshTokenService,
                           IUserService userService,
                           IJwtTokenService tokenService)
    {
        _refreshTokenService = refreshTokenService;
        _userService = userService;
        _tokenService = tokenService;
    }

    [HttpPost("access-token")]
    public async Task<IActionResult> AccessToken()
    {
        string? refreshTokencok = Request.Cookies["refreshToken"];

        if (refreshTokencok == null) return Unauthorized("Login Expired Please Login Again.");

        var accessToken = Request.Cookies["accessToken"];
        if(accessToken == null)
        {
            
            var storedToken = await _refreshTokenService.GetValidateRefreshTokenAsync(refreshTokencok);
            if (storedToken == null || storedToken.ExpiresAt < DateTime.UtcNow || storedToken.IsRevoke)
            {
                return Unauthorized("Invalid refresh token Please Login again to reniew the refresh token.");
            }

            var user = await _userService.GetByIdAsync(storedToken.UserId);

            if (user == null)
            {
                return Unauthorized("User is invalid");
            }

            var newGenerateAccessToken = _tokenService.GenerateToken(user.Id, user.Username, user.IsTwoFactorEnabled, user.IsTwoFactorVerified);
            var refreshTokenRenewTime = (storedToken.ExpiresAt - DateTime.UtcNow).Minutes;

            accessToken = newGenerateAccessToken;

            var shortCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddMinutes(15)
            };
            var longCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddDays(1)
            };

            if (refreshTokenRenewTime <= 30)
            {
                var expireDate = DateTime.UtcNow.AddDays(1);

                storedToken.TokenHash = _tokenService.GenerateRefreshToken();

                var tokenUpdate = await _refreshTokenService.RenewRefreshTokenAsync(storedToken.TokenHash, expireDate);

                if (tokenUpdate <= 0)
                    return Unauthorized("Refresh token cant renew.");
            }

            Response.Cookies.Append("accessToken", accessToken, shortCookieOptions);
            Response.Cookies.Append("refreshToken", storedToken.TokenHash, longCookieOptions);
        }

        return Ok(new { accessToken });
    }

}
