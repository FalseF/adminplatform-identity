using AdminPlatform.Identity.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminPlatform.WebApi.Controllers;

[ApiController]
[Route("api/users/[controller]")]
//[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly IRefreshTokenService _refreshTokenService;

    public UsersController(IRefreshTokenService refreshTokenService)
    {
        _refreshTokenService = refreshTokenService;
    }

    [HttpGet("block-user")]
    [Authorize]
    public async Task<IActionResult> BlockUser([FromQuery] int blockedUserId)
    {
        string? refreshTokencok = Request.Cookies["refreshToken"];

        if (blockedUserId < 0)
            return BadRequest("User not authenticated.");

        var isBlock = await _refreshTokenService.BlockRefreshTokenAsync(refreshTokencok);
        if (isBlock <= 0) return BadRequest("cant block the user.");

        return Ok("The user have been successfully blocked");
    }
}
