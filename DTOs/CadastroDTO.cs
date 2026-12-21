using System.ComponentModel.DataAnnotations;

namespace Banca_online.DTOs
{
    public class CadastroDTO
    {
        [Required]
        [StringLength(120, MinimumLength = 2)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Senha { get; set; } = string.Empty;

        // "Responsavel" ou "Professor"
        [Required]
        public string Perfil { get; set; } = string.Empty;

        // Campo para o perfil de Professor
        public string? Formacao { get; set; }
        public string? DisciplinasHabilitadas { get; set; }
        public string? BioCarreira { get; set; }
        public decimal? ValorBaseAula { get; set; }
        public decimal? AcrescimoPorMateria { get; set; }

        // Campo para o perfil de Responsável (1.º ao 6.º ano)
        public string? NomeAluno { get; set; }

        [Range(1, 6)]
        public int? AnoEscolar { get; set; }
        public string? Necessidades { get; set; }
    }
}
    



