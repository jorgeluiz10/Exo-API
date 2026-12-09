using ExoApi.DTOs;
using ExoApi.Exceptions;
using ExoApi.Interfaces;
using ExoApi.Models;

namespace ExoApi.Services;

public class ProjetoService(IProjetoRepository repository) : IProjetoService
{
    public async Task<List<ProjetoResponseDto>> ListarAsync()
    {
        var projetos = await repository.ListarAsync();
        return projetos.Select(ProjetoResponseDto.De).ToList();
    }

    public async Task<ProjetoResponseDto> ObterPorIdAsync(int id)
    {
        var projeto = await repository.ObterPorIdAsync(id)
            ?? throw new NotFoundException($"Projeto {id} não encontrado.");
        return ProjetoResponseDto.De(projeto);
    }

    public async Task<ProjetoResponseDto> CriarAsync(ProjetoRequestDto dto)
    {
        var nome = dto.Nome.Trim();

        if (await repository.NomeExisteAsync(nome))
            throw new ConflictException($"Já existe um projeto com o nome '{nome}'.");

        var projeto = new Projeto
        {
            Nome = nome,
            Descricao = dto.Descricao?.Trim(),
            DataInicio = dto.DataInicio!.Value.Date,
            Status = dto.Status
        };

        await repository.AdicionarAsync(projeto);
        return ProjetoResponseDto.De(projeto);
    }

    public async Task<ProjetoResponseDto> AtualizarAsync(int id, ProjetoRequestDto dto)
    {
        var projeto = await repository.ObterPorIdAsync(id)
            ?? throw new NotFoundException($"Projeto {id} não encontrado.");

        var nome = dto.Nome.Trim();

        if (await repository.NomeExisteAsync(nome, id))
            throw new ConflictException($"Já existe um projeto com o nome '{nome}'.");

        projeto.Nome = nome;
        projeto.Descricao = dto.Descricao?.Trim();
        projeto.DataInicio = dto.DataInicio!.Value.Date;
        projeto.Status = dto.Status;

        await repository.AtualizarAsync(projeto);
        return ProjetoResponseDto.De(projeto);
    }

    public async Task RemoverAsync(int id)
    {
        var projeto = await repository.ObterPorIdAsync(id)
            ?? throw new NotFoundException($"Projeto {id} não encontrado.");

        await repository.RemoverAsync(projeto);
    }
}
