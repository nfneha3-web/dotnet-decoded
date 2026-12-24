using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace JwtDemo.Api;

public class TokenService(SymmetricSecurityKey key)
{
    public const string Issuer = "jwt-demo";
    public const string Audience = "jwt-demo-api";

    public string CreateToken(string userName, string role, DateTime expiresUtc)
    {
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([new Claim("sub", userName), new Claim("role", role)]),
            Issuer = Issuer,
            Audience = Audience,
            NotBefore = expiresUtc.AddMinutes(-15),
            Expires = expiresUtc,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}
