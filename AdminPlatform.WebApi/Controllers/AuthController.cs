using AdminPlatform.Identity.Application.DTOs;
using AdminPlatform.Identity.Application.DTOs.User;
using AdminPlatform.Identity.Application.Interfaces.Common;
using AdminPlatform.Identity.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace AdminPlatform.WebApi.Controllers;

[ApiController]
[Route("api/auth/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly IAuthService _authService;
    private readonly IUserContext _userContext;
    private readonly IJwtTokenService _tokenService;

    public AuthController(IRefreshTokenService refreshTokenService,
                        IAuthService authService,
                        IUserContext userContext,
                        IJwtTokenService tokenService
                        )
    {
        _refreshTokenService = refreshTokenService;
        _authService = authService;
        _userContext = userContext;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserDto user)
    {
        if (user == null ||
            string.IsNullOrWhiteSpace(user.Email) ||
            string.IsNullOrWhiteSpace(user.Username) ||
            string.IsNullOrWhiteSpace(user.PasswordHash))
        {
            return BadRequest("Please fill out user information correctly.");
        }

        var registered = await _authService.RegisterAsync(user);

        return Ok(registered);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (dto == null ||
            string.IsNullOrWhiteSpace(dto.Username) ||
            string.IsNullOrWhiteSpace(dto.Password))
        {
            return BadRequest("Username and password are required.");
        }

        var user = await _authService.LoginAsync(dto.Username, dto.Password);
        if (user == null)
        {
            return Unauthorized("Invalid credentials.");
        }

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = DateTime.UtcNow.AddDays(1)
        };
        Response.Cookies.Append("Is-Authenticated", "true", cookieOptions);

        var accessToken = await StoreTokenAsync(user.Id, user.Email, user.IsTwoFactorEnabled, false,true);

        if (!user.IsTwoFactorEnabled)
        {
            return Ok($"You are access-token = {accessToken}");
        }

        var tempAccessToken = await StoreTokenAsync(user.Id, user.Email, user.IsTwoFactorEnabled, false, false);

            Response.Cookies.Delete("Is-2Fa-Verified");
      
        return Ok($"Please verify two-factor authentication using temp-accessToken = {tempAccessToken}" +
            $" An OTP will be sent to {user.Email} this mail.");

    }
    private  async Task<string> StoreTokenAsync(int userId, string email, bool is2FaEnable, bool is2FaVarified, bool isStoreRefreshToken)
    {
        var accessToken = _tokenService.GenerateToken(userId, email, is2FaEnable, is2FaVarified);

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

        if (isStoreRefreshToken)
        {
            var refreshToken = _tokenService.GenerateRefreshToken();

            await _refreshTokenService.AddAsync(new RefreshTokenDto
            {
                UserId = userId,
                TokenHash = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddDays(1),
                CreatedAt = DateTime.UtcNow,
                IsRevoke = false
            });

            Response.Cookies.Append("refreshToken", refreshToken, longCookieOptions);
        }

        Response.Cookies.Append("accessToken", accessToken, shortCookieOptions);

        return accessToken;
    }

    [HttpPost("2fa/verify")]
    [EndpointName("Verify2Fa")]
    [Authorize]
    public async Task<IActionResult> Verify2Fa([FromBody] string otp)
    {

        // Check authentication
        var isAuthenticated = Request.Cookies["Is-Authenticated"];
        if ((isAuthenticated != "true"))
        {
            return Unauthorized("User is not authenticated.");
        }

        // Check if already 2FA verified
        var IsTwoFactorVerified = Request.Cookies["Is-2Fa-Verified"];
        if (IsTwoFactorVerified == "true")
        {
            return Ok("You are already verified.Please get the access token from the /access-token endpoint.");
        }

        await _authService.Verify2FaAsync(_userContext.UserId, otp);

        var accessToken = await StoreTokenAsync(_userContext.UserId,_userContext.Email,true,true,true);

        // Set 2FA verified cookie
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = DateTime.UtcNow.AddDays(1)
        };

        Response.Cookies.Append("Is-2Fa-Verified", "true", cookieOptions);

        return Ok($"2FA verification successful. your accesstoke = {accessToken}");
    }

    [HttpPost("2fa/resend")]
    [EndpointName("Resend2Fa")]
    [Authorize]
    public async Task<IActionResult> Resend2Fa()
    {
        // Check authentication
        var isAuthenticated = Request.Cookies["Is-Authenticated"];
        if (isAuthenticated != "true")
        {
            return Unauthorized("User is not authenticated.");
        }

        // Check if already 2FA verified
        var IsTwoFactorVerified = Request.Cookies["Is-2Fa-Verified"];
        if (IsTwoFactorVerified == "true")
        {
            return Ok("You are already verified.");
        }

       var otp = await _authService.Resend2FaAsync(_userContext.UserId);
       
        // TODO: Send OTP via email/SMS instead of returning it
        return Ok($"OTP has been resent successfully.{otp}");
    }

    [HttpPost("2fa/enable")]
    [Authorize]
    public async Task<IActionResult> Enable2Fa()
    {
        var otp = await _authService.EnableTwoFactorAsync(_userContext.UserId);
        return Ok($"2FA enabled. OTP sent {otp}.");
    }

    [HttpPut("{id}/disable-2fa")]
    [Authorize]
    public async Task<IActionResult> Disable2FA(int id)
    {
        await _authService.DisableTwoFactorAsync(id);
        return Ok("Successfully disable2fa.");
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        string? refreshTokencok = Request.Cookies["refreshToken"];

        Response.Cookies.Delete("refreshToken");
        Response.Cookies.Delete("accessToken");
        Response.Cookies.Delete("Is-2Fa-Varified");
        Response.Cookies.Delete("Is-Authenticated");

        if (refreshTokencok != null)
        {
            _refreshTokenService.DeleteByTokenAsync(refreshTokencok);
        }

        return Ok("Successfully Logout.");
    }

}
