using Hospital_Management.Models;

using Microsoft.IdentityModel.Tokens;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class JwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        // CLAIMS
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Username),

            // ROLE
            new Claim(ClaimTypes.Role, user.Role),

            // USER ID
            new Claim("UserId", user.Id.ToString())
        };

        // SECRET KEY
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
                _configuration["Jwt:Key"]
            )
        );

        // SIGNING
        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        // TOKEN
        var token = new JwtSecurityToken(

            issuer: _configuration["Jwt:Issuer"],

            audience: _configuration["Jwt:Audience"],

            claims: claims,

            expires: DateTime.Now.AddHours(5),

            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}