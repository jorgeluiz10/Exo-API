using ExoApi.DTOs;
using ExoApi.Interfaces;
using ExoApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProjetosController(IProjetoService service) : ControllerBase
{
    /// <summary>Lista todos os projetos.</summary>
    /// <response code="200">Lista de projetos.</response>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<ProjetoResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProjetoResponseDto>>> Listar() =>
        Ok(await service.ListarAsync());

    /// <summary>Busca um projeto pelo identificador.</summary>
    /// <param name="id">Identificador do projeto.</param>
    /// <response code="200">Projeto encontrado.</response>
    /// <response code="404">Projeto não encontrado.</response>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ProjetoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProjetoResponseDto>> ObterPorId(int id) =>
        Ok(await service.ObterPorIdAsync(id));

    /// <summary>Cadastra um novo projeto. Exige autenticação.</summary>
    /// <response code="201">Projeto criado.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="401">Não autenticado.</response>
    /// <response code="409">Já existe projeto com o mesmo nome.</response>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ProjetoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProjetoResponseDto>> Criar(ProjetoRequestDto dto)
    {
        var criado = await service.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
    }

    /// <summary>Altera um projeto existente. Exige autenticação.</summary>
    /// <param name="id">Identificador do projeto.</param>
    /// <response code="200">Projeto atualizado.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="401">Não autenticado.</response>
    /// <response code="404">Projeto não encontrado.</response>
    /// <response code="409">Já existe projeto com o mesmo nome.</response>
    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ProjetoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProjetoResponseDto>> Atualizar(int id, ProjetoRequestDto dto) =>
        Ok(await service.AtualizarAsync(id, dto));

    /// <summary>Exclui um projeto. Somente administradores autenticados.</summary>
    /// <param name="id">Identificador do projeto.</param>
    /// <response code="204">Projeto excluído.</response>
    /// <response code="401">Não autenticado.</response>
    /// <response code="403">Usuário sem permissão (exige perfil Administrador).</response>
    /// <response code="404">Projeto não encontrado.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Perfis.Administrador)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        await service.RemoverAsync(id);
        return NoContent();
    }
}
