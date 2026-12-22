using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using Microsoft.IdentityModel.Tokens;

namespace LampOfWisdom.Backend.Services;

public sealed record IssuedAccessToken(string Token, DateTime ExpiresAtUtc);

public interface IAccessTokenService
{
    IssuedAccessToken Issue(LampUser user);
}

public sealed class AccessTokenService : IAccessTokenService
{
    private readonly JwtAuthOptions _options;

    public AccessTokenService(JwtAuthOptions options)
    {
        _options = options;
    }

    public IssuedAccessToken Issue(LampUser user)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(_options.AccessTokenMinutes);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new Claim(JwtRegisteredClaimNames.Name, user.DisplayName),
            new Claim(ClaimTypes.Name, user.DisplayName),
            new Claim("role", user.PlatformRole),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };
        var token = new JwtSecurityToken(
            _options.Issuer,
            _options.Audience,
            claims,
            notBefore: DateTime.UtcNow,
            expires: expiresAt,
            signingCredentials: credentials);

        return new IssuedAccessToken(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
