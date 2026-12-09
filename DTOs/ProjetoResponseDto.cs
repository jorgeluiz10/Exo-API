using ExoApi.Models;

namespace ExoApi.DTOs;

public class ProjetoResponseDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateTime DataInicio { get; set; }
    public StatusProjeto Status { get; set; }

    public static ProjetoResponseDto De(Projeto p) => new()
    {
        Id = p.Id,
        Nome = p.Nome,
        Descricao = p.Descricao,
        DataInicio = p.DataInicio,
        Status = p.Status
    };
}
