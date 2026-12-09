namespace ExoApi.Models;

public class Projeto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateTime DataInicio { get; set; }
    public StatusProjeto Status { get; set; } = StatusProjeto.Planejado;
}
