using ExoApi.Contexts;
using ExoApi.Interfaces;
using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Repositories;

public class UsuarioRepository(ExoApiContext context) : IUsuarioRepository
{
    public Task<Usuario?> ObterPorEmailAsync(string email) =>
        context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);

    public Task<bool> EmailExisteAsync(string email) =>
        context.Usuarios.AnyAsync(u => u.Email == email);

    public async Task AdicionarAsync(Usuario usuario)
    {
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();
    }
}
