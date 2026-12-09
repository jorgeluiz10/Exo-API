using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ExoApi.DTOs;
using ExoApi.Interfaces;
using ExoApi.Models;
using Microsoft.IdentityModel.Tokens;

namespace ExoApi.Services;

public class TokenService(IConfiguration configuration) : ITokenService
{
    public TokenResponseDto GerarToken(Usuario usuario)
    {
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);
        var expiraEm = DateTime.UtcNow.AddMinutes(configuration.GetValue("Jwt:ExpiracaoMinutos", 60));

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Perfil)
        };

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: expiraEm,
            signingCredentials: credenciais);

        return new TokenResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiraEm = expiraEm,
            Perfil = usuario.Perfil
        };
    }
}
