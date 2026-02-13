using AdminPlatform.Identity.Application.Interfaces.IServices;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AdminPlatform.Identity.Application.Services;

public class JwtTokenService : IJwtTokenService
{
    private readonly string _secretKey;
    private readonly int _expiryMinutes;

    public JwtTokenService(string secretKey, int expiryMinutes)
    {
        _secretKey = secretKey;
        _expiryMinutes = expiryMinutes;
    }

    public string GenerateToken(int userId, string username, bool isTwoFactorEnabled = false, bool isTwoFactorVerified = false)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, username),
            new Claim(JwtRegisteredClaimNames.Email, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("is_2fa_enabled", isTwoFactorEnabled.ToString().ToLower()),
            new Claim("is_2fa_verified", isTwoFactorVerified.ToString().ToLower())
        };

        var token = new JwtSecurityToken(
            issuer: "HiveAPI",
            audience: "HiveAPIUsers",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_expiryMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    public string GenerateRefreshToken()
    {
        var randomNumber = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        return Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(randomNumber)));
    }
}
