using System.ComponentModel.DataAnnotations;

namespace Banca_online.Models
{
    public class Professor : Pessoa
    {
        public string ProfessorId { get; set; } = string.Empty;

        [Required, MaxLength(80)]
        public string Disciplina { get; set; } = string.Empty;

        [MaxLength(150)]
        public string Formacao { get; set; } = string.Empty;

        [MaxLength(500)]
        public string BioCarreira { get; set; } = string.Empty;

        [MaxLength(300)]
        public string DisciplinasHabilitadasCsv { get; set; } = string.Empty;

        public decimal ValorBaseAula { get; set; } = 50m;

        public decimal AcrescimoPorMateria { get; set; } = 15m;
    }
}
