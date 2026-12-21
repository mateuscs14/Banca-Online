using System.ComponentModel.DataAnnotations;

namespace Banca_online.Models;

public enum PerfilUsuario
{
    Responsavel = 1,
    Professor = 2,
    Admin = 3
}


public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public PerfilUsuario Perfil { get; set; }
    public string? FotoUrl { get; set; }
    public bool MensalidadeAtiva { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}


