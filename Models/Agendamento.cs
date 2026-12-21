using System.ComponentModel.DataAnnotations;

namespace Banca_online.Models
{
    public enum ModalidadeAula
    {
        Online = 1,
        Presencial = 2
    }

    public enum EstadoAgendamento
    {
        Pendente = 1,
        Confirmado = 2,
        Concluido = 3,
        Cancelado = 4
    }

    public class Agendamento
    {
        public int Id { get; set; }

        [Required]
        public int ResponsavelUsuarioId { get; set; }

        [Required]
        public int ProfessorUsuarioId { get; set; }

        [Required]
        public ModalidadeAula Modalidade { get; set; }

        public EstadoAgendamento Estado { get; set; } = EstadoAgendamento.Pendente;

        [Required]
        public DateTime DataHoraAula { get; set; }

        [Required, MaxLength(300)]
        public string MateriasCsv { get; set; } = string.Empty;

        public decimal ValorBruto { get; set; }
        public decimal TaxaPlataforma { get; set; } // 5%
        public decimal ValorLiquidoProfessor { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    }
}

