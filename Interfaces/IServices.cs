using ExoApi.DTOs;
using ExoApi.Models;

namespace ExoApi.Interfaces;

public interface IProjetoService
{
    Task<List<ProjetoResponseDto>> ListarAsync();
    Task<ProjetoResponseDto> ObterPorIdAsync(int id);
    Task<ProjetoResponseDto> CriarAsync(ProjetoRequestDto dto);
    Task<ProjetoResponseDto> AtualizarAsync(int id, ProjetoRequestDto dto);
    Task RemoverAsync(int id);
}

public interface IAuthService
{
    Task<TokenResponseDto> LoginAsync(LoginDto dto);
    Task<UsuarioResponseDto> RegistrarAsync(RegistrarDto dto);
}

public interface ITokenService
{
    TokenResponseDto GerarToken(Usuario usuario);
}
