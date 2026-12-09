using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Contexts;

public class ExoApiContext(DbContextOptions<ExoApiContext> options) : DbContext(options)
{
    public DbSet<Projeto> Projetos => Set<Projeto>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Projeto>(e =>
        {
            e.ToTable("Projetos");
            e.Property(p => p.Nome).HasMaxLength(150).IsRequired();
            e.HasIndex(p => p.Nome).IsUnique();
            e.Property(p => p.Descricao).HasMaxLength(500);
            e.Property(p => p.DataInicio).HasColumnType("date");
            e.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("Usuarios");
            e.Property(u => u.Email).HasMaxLength(255).IsRequired();
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Senha).HasMaxLength(120).IsRequired();
            e.Property(u => u.Perfil).HasMaxLength(20).IsRequired();
        });
    }
}
