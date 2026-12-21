using System.ComponentModel.DataAnnotations;

namespace Banca_online.Models
{
    public class Responsavel : Pessoa
    {
        public string ResponsavelId { get; set; } = string.Empty;

        [MaxLength(120)]
        public string NomeAluno { get; set; } = string.Empty;

        [Range(1, 6)]
        public int AnoEscolar { get; set; } = 1;

        [MaxLength(300)]
        public string NecessidadesCsv { get; set; } = string.Empty;

    }
}
