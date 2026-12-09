using ExoApi.DTOs;
using ExoApi.Exceptions;
using ExoApi.Interfaces;
using ExoApi.Models;

namespace ExoApi.Services;

public class AuthService(IUsuarioRepository repository, ITokenService tokenService) : IAuthService
{
    public async Task<TokenResponseDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var usuario = await repository.ObterPorEmailAsync(email);

        // Mesma mensagem para e-mail inexistente e senha errada (não revela qual falhou)
        if (usuario is null || !BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.Senha))
            throw new CredenciaisInvalidasException();

        return tokenService.GerarToken(usuario);
    }

    public async Task<UsuarioResponseDto> RegistrarAsync(RegistrarDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await repository.EmailExisteAsync(email))
            throw new ConflictException("Já existe um usuário com este e-mail.");

        var usuario = new Usuario
        {
            Email = email,
            Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
            Perfil = Perfis.Comum // autoregistro nunca cria administrador
        };

        await repository.AdicionarAsync(usuario);

        return new UsuarioResponseDto { Id = usuario.Id, Email = usuario.Email, Perfil = usuario.Perfil };
    }
}
