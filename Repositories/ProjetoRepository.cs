using ExoApi.Contexts;
using ExoApi.Interfaces;
using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Repositories;

public class ProjetoRepository(ExoApiContext context) : IProjetoRepository
{
    public Task<List<Projeto>> ListarAsync() =>
        context.Projetos.AsNoTracking().OrderBy(p => p.Id).ToListAsync();

    public Task<Projeto?> ObterPorIdAsync(int id) =>
        context.Projetos.FirstOrDefaultAsync(p => p.Id == id);

    public Task<bool> NomeExisteAsync(string nome, int? ignorarId = null) =>
        context.Projetos.AnyAsync(p => p.Nome == nome && (ignorarId == null || p.Id != ignorarId));

    public async Task AdicionarAsync(Projeto projeto)
    {
        context.Projetos.Add(projeto);
        await context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Projeto projeto)
    {
        context.Projetos.Update(projeto);
        await context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Projeto projeto)
    {
        context.Projetos.Remove(projeto);
        await context.SaveChangesAsync();
    }
}
