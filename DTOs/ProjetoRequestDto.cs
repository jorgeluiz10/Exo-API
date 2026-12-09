using System.ComponentModel.DataAnnotations;
using ExoApi.Models;

namespace ExoApi.DTOs;

/// <summary>Dados para cadastro ou alteração de um projeto.</summary>
public class ProjetoRequestDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "A data de início é obrigatória.")]
    public DateTime? DataInicio { get; set; }

    public StatusProjeto Status { get; set; } = StatusProjeto.Planejado;
}
