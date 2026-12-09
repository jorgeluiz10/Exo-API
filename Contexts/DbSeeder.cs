using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Contexts;

public static class DbSeeder
{
    /// <summary>Cria o administrador inicial (senha com hash BCrypt) se ainda não existir.</summary>
    public static async Task CriarAdminInicialAsync(ExoApiContext context, IConfiguration configuration)
    {
        var email = configuration["AdminInicial:Email"]?.Trim().ToLowerInvariant();
        var senha = configuration["AdminInicial:Senha"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha)) return;
        if (await context.Usuarios.AnyAsync(u => u.Email == email)) return;

        context.Usuarios.Add(new Usuario
        {
            Email = email,
            Senha = BCrypt.Net.BCrypt.HashPassword(senha),
            Perfil = Perfis.Administrador
        });

        await context.SaveChangesAsync();
    }
}
