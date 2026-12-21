using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Aurelle.Model.Entities;

using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Aurelle.Service.Security;

public class JwtTokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    public JwtTokenService(
        IConfiguration configuration
    )
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        var key = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "A configuração Jwt:Key não foi encontrada."
            );

        var issuer = _configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException(
                "A configuração Jwt:Issuer não foi encontrada."
            );

        var audience = _configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException(
                "A configuração Jwt:Audience não foi encontrada."
            );

        var expirationValue =
            _configuration["Jwt:ExpirationInMinutes"];

        var expirationInMinutes =
            int.TryParse(
                expirationValue,
                out var parsedExpiration
            )
                ? parsedExpiration
                : 120;

        var userRole = string.Equals(
            user.Role?.Trim(),
            "Admin",
            StringComparison.OrdinalIgnoreCase
        )
            ? "Admin"
            : "Client";

        var claims = new List<Claim>
        {
            new(
                ClaimTypes.NameIdentifier,
                user.UserId.ToString()
            ),

            new(
                ClaimTypes.Name,
                user.FullName
            ),

            new(
                ClaimTypes.Email,
                user.Email
            ),

            new(
                ClaimTypes.Role,
                userRole
            ),
        };

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(key)
        );

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                expirationInMinutes
            ),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}