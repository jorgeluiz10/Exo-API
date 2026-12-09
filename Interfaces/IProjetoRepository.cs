using ExoApi.Models;

namespace ExoApi.Interfaces;

public interface IProjetoRepository
{
    Task<List<Projeto>> ListarAsync();
    Task<Projeto?> ObterPorIdAsync(int id);
    Task<bool> NomeExisteAsync(string nome, int? ignorarId = null);
    Task AdicionarAsync(Projeto projeto);
    Task AtualizarAsync(Projeto projeto);
    Task RemoverAsync(Projeto projeto);
}
