using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace MoniPipe.Api.IntegrationTests.Fixtures;

/// <summary>Mints HS256-signed JWTs for integration tests, bypassing Keycloak.</summary>
public static class TestTokenBuilder
{
    public const string SigningKey = "monipipe-integration-tests-signing-key-please-ignore";
    public const string Issuer = "monipipe-tests";
    public const string Audience = "monipipe-api";

    public static string Build(string subject = "test-user", params string[] roles)
    {
        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, subject),
            new(JwtRegisteredClaimNames.Name, subject),
            new(JwtRegisteredClaimNames.PreferredUsername, subject),
        };
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var token = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: creds);

        return handler.WriteToken(token);
    }
}
