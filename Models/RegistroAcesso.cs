using System.ComponentModel.DataAnnotations;

namespace Banca_online.Models
{
    public class RegistroAcesso
    {
        public int Id { get; set; }
        public int? UsuarioId { get; set; }

        [Required, MaxLength(200)]
        public string Rota { get; set; } = string.Empty;

        [MaxLength(64)]
        public string? Perfil { get; set; }

        public DateTime AcessadoEm { get; set; } = DateTime.UtcNow;
    }
}

