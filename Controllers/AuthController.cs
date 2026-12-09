using ExoApi.DTOs;
using ExoApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExoApi.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController(IAuthService authService) : ControllerBase
{
    /// <summary>Autentica o usuário e devolve um token JWT.</summary>
    /// <response code="200">Login realizado com sucesso.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="401">E-mail ou senha inválidos.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(TokenResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenResponseDto>> Login(LoginDto dto) =>
        Ok(await authService.LoginAsync(dto));

    /// <summary>Cadastra um novo usuário com perfil Comum.</summary>
    /// <response code="201">Usuário criado.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="409">E-mail já cadastrado.</response>
    [HttpPost("registrar")]
    [ProducesResponseType(typeof(UsuarioResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioResponseDto>> Registrar(RegistrarDto dto)
    {
        var usuario = await authService.RegistrarAsync(dto);
        return StatusCode(StatusCodes.Status201Created, usuario);
    }
}
