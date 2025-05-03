using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace BeerAndBrewery.Modules.Identity;

internal class JwtService(SymmetricSecurityKey issuerSigningKey, string issuer, string audience, int accessTokenExpirationMinutes)
{
    public string GenerateAccessToken(IEnumerable<string> roles)
    {
        var credentials = new SigningCredentials(issuerSigningKey, SecurityAlgorithms.HmacSha256);
        var expirationTime = DateTime.UtcNow.AddMinutes(accessTokenExpirationMinutes);
        var roleClaims = roles.Select(roleName => new Claim(ClaimTypes.Role, roleName));

        var token = new JwtSecurityToken(
            issuer,
            audience,
            roleClaims,
            DateTime.UtcNow,
            expirationTime,
            credentials);

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
        return accessToken;
    }
}
