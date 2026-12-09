namespace ExoApi.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty; // hash BCrypt
    public string Perfil { get; set; } = Perfis.Comum;
}

public static class Perfis
{
    public const string Administrador = "Administrador";
    public const string Comum = "Comum";
}
